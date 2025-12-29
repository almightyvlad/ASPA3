using DAL004;
using Microsoft.AspNetCore.Diagnostics;
internal class Program
{
    public static class Validation
    {
        public class SurnameFilter : IEndpointFilter
        {
            public static IRepository repository { get; set; }
            public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
            {
                Celebrity? celebrity = context.GetArgument<Celebrity>(0);

                if (celebrity == null)
                {
                    throw new AddCelebrityException("/Celebrities error, celebrity == null");
                }

                if (string.IsNullOrWhiteSpace(celebrity.Surname))
                {
                    throw new AddCelebrityException("/Celebrities error, Surname is empty or null");
                }

                if (repository.getAllCelebrities().Any(c => 
                    !string.IsNullOrWhiteSpace(c.Surname) &&
                    c.Surname.Equals(celebrity.Surname, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new AddCelebrityConflictException($"Value: POST /Celebrities error, Surname is doubled");
                }

                return await next(context);
            }
        }
        public class PhotoExistFilter : IEndpointFilter
        {
            public static IRepository repository { get; set; }
            public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
            {
                Celebrity? celebrity = context.GetArgument<Celebrity>(0);

                if (celebrity == null)
                {
                    throw new AddCelebrityException("/Celebrities error, celebrity == null");
                }

                string fileName = Path.GetFileName(celebrity.PhotoPath);
                string fullPath = Path.Combine(repository.BasePath, fileName);

                if (!File.Exists(fullPath))
                {
                    context.HttpContext.Response.Headers.Add("X-celebrity", $"NotFound = {fileName}");
                }


                return await next(context);
            }
        }
        public class PutFilter : IEndpointFilter
        {
            public static IRepository repository { get; set; }
            public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
            {
                Celebrity? celebrity = context.GetArgument<Celebrity>(1);

                if (string.IsNullOrEmpty(celebrity.Surname))
                {
                    throw new UpdateByIdException("PUT error, celebrity.Surname == null");
                }

                return await next(context);
            }
        }

        public class DeleteFilter : IEndpointFilter
        {
            public static IRepository repository { get; set; }

            public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
            {
                int id = context.GetArgument<int>(0);

                if (repository.getCelebrityById(id) == null)
                {
                    throw new DeleteByIdException($"DELETE /Celebrities error, Id = {id}");
                }

                return await next(context);
            }
        }

    }
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        RouteGroupBuilder api = app.MapGroup("/Celebrities");

        Repository.JSONFileName = "Celebrities.json";
        using (IRepository repository = Repository.Create("Celebrities"))
        {
            app.UseExceptionHandler("/Celebrities/Error");

            api.MapGet("/", () => repository.getAllCelebrities());
            api.MapGet("/{id:int}", (int id) => {

                Celebrity? celebrity = repository.getCelebrityById(id);

                if (celebrity == null) throw new FoundByIdException($"Celebrity Id = {id}");

                return celebrity;
            });

            Validation.SurnameFilter.repository 
                = Validation.PhotoExistFilter.repository 
                = Validation.DeleteFilter.repository
                = Validation.PutFilter.repository = repository;

            api.MapPost("/", (Celebrity celebrity) =>
            {
                int? id = repository.addCelebrity(celebrity);

                if (id == null) throw new AddCelebrityException("/Celebrities error, id == null");

                if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");

                return new Celebrity((int)id, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath);
            })
            .AddEndpointFilter<Validation.SurnameFilter>() // объединены 2 проверки: на пустое и дублирующееся имя
            .AddEndpointFilter<Validation.PhotoExistFilter>(); // проверка наличия файла фотографии

            api.MapDelete("/{id:int}", (int id) =>
            {
                //if (repository.delCelebrityById(id) == false) throw new DeleteByIdException($"DELETE /Celebrities error, Id = {id} ");

                if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");

                return Results.Ok($"Celebrity with Id = {id} deleted");

            })
            .AddEndpointFilter<Validation.DeleteFilter>();

            api.MapPut("/{id:int}", (int id, Celebrity celebrity) =>
            {
                int? newId = null;

                if ((newId = repository.updCelebrityById(id, celebrity)) == null) throw new UpdateByIdException($"Id: {id}");
                if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");

                return new Celebrity((int)id, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath);
            })
            .AddEndpointFilter<Validation.PutFilter>();

            api.MapGet("/test-panic", () =>
            {
                string? s = null;
                return s.ToString();
            });

            app.MapFallback((HttpContext ctx) => Results.NotFound(new { error = $"path {ctx.Request.Path} not supported" }));

            api.Map("/Error", (HttpContext ctx) =>
            {
                Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;

                IResult rc = Results.Problem(detail: $"Could not find file {Path.Combine(repository.BasePath, Repository.JSONFileName)}", instance: app.Environment.EnvironmentName, title: "ASPA004", statusCode: 500);

                if (ex != null)
                {
                    if (ex is UpdateByIdException) rc = Results.NotFound(ex.Message);
                    if (ex is DeleteByIdException) rc = Results.NotFound(ex.Message);
                    if (ex is FoundByIdException) rc = Results.NotFound(ex.Message);
                    if (ex is BadHttpRequestException) rc = Results.BadRequest(ex.Message);
                    if (ex is SaveException)
                        rc = Results.Problem(title: "ASPA004/SaveChanges", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
                    if (ex is AddCelebrityException)
                        rc = Results.Problem(title: "ASPA004/addCelebrity", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
                    if (ex is AddCelebrityConflictException)
                        rc = Results.Conflict(ex.Message);
                }

                return rc;
            });

            app.Run();

        }
    }
}

public class UpdateByIdException : Exception { public UpdateByIdException(string message) : base($"Update by Id: {message}") { } }
public class DeleteByIdException : Exception { public DeleteByIdException(string message) : base($"Delete by Id: {message}") { } };
public class FoundByIdException : Exception { public FoundByIdException(string message) : base($"Found by Id: {message}") { } }
public class SaveException : Exception { public SaveException(string message) : base($"SaveChanges error: {message}") { } }
public class AddCelebrityException : Exception { public AddCelebrityException(string message) : base($"AddCelebrityException error: {message}") { } }
public class AddCelebrityConflictException : Exception { public AddCelebrityConflictException(string message) : base(message) { } }