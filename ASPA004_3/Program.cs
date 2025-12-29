using DAL004;
using Microsoft.AspNetCore.Diagnostics;
internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        Repository.JSONFileName = "Celebrities.json";
        using (IRepository repository = Repository.Create("Celebrities"))
        {
            app.UseExceptionHandler("/Celebrities/Error");

            app.MapGet("/Celebrities", () => repository.getAllCelebrities());
            app.MapGet("/Celebrities/{id:int}", (int id) => {

                Celebrity? celebrity = repository.getCelebrityById(id);

                if (celebrity == null) throw new FoundByIdException($"Celebrity Id = {id}");

                return celebrity;
            });

            app.MapPost("/Celebrities", (Celebrity celebrity) =>
            {
                int? id = repository.addCelebrity(celebrity);

                if (id == null) throw new AddCelebrityException("/Celebrities error, id == null");
                if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");

                return new Celebrity((int)id, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath);
            });

            app.MapDelete("/Celebrities/{id:int}", (int id) =>
            {
                if (repository.delCelebrityById(id) == false) throw new DeleteByIdException($"DELETE /Celebrities error, Id = {id} ");

                if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");

                return Results.Ok($"Celebrity with Id = {id} deleted");

            });

            app.MapPut("/Celebrities/{id:int}", (int id, Celebrity celebrity) =>
            {

                int? newId = null;

                if ((newId = repository.updCelebrityById(id, celebrity)) == null) throw new UpdateByIdException($"Id: {id}");
                if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");

                return new Celebrity((int)id, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath);
            });

            app.MapGet("/Celebrities/test-panic", () =>
            {
                string? s = null;
                return s.ToString();
            });

            app.MapFallback((HttpContext ctx) => Results.NotFound(new { error = $"path {ctx.Request.Path} not supported" }));

            app.Map("/Celebrities/Error", (HttpContext ctx) =>
            {
                Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;

                //  rc = Results.Problem(detail: "Panic", instance: app.Environment.EnvironmentName, title: "ASPA004", statusCode: 500);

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