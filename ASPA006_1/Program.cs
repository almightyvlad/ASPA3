
using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Options;

public class CelebritiesConfig
{
    public string ConnectionString { get; set; } = string.Empty;
    public string PhotosFolder { get; set; } = string.Empty;
}
internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Configuration.AddJsonFile("Celebrities.config.json", optional: false, reloadOnChange: true);

        builder.Services.Configure<CelebritiesConfig>(builder.Configuration.GetSection("Celebrities"));

        builder.Services.AddScoped<IRepository, Repository>((IServiceProvider p) =>
        {
            CelebritiesConfig config = p.GetRequiredService<IOptions<CelebritiesConfig>>().Value;

            return new Repository(config.ConnectionString);
        });

        var app = builder.Build();

        app.UseExceptionHandler("/error");

        app.UseDefaultFiles();
        app.UseStaticFiles();

        // ------- Знаменитости (Celebrities) ---------
        var celebrities = app.MapGroup("api/Celebrities");

        // все знаменитости
        celebrities.MapGet("/", (IRepository repo) => repo.GetAllCelebrities());
        // знаменитость по Id
        celebrities.MapGet("/{id:int:min(1)}", (IRepository repo, int id) => repo.GetCelebrityById(id));
        // знаменитость по Id события
        celebrities.MapGet("/Lifeevents/{id:int:min(1)}", (IRepository repo, int id) => repo.GetCelebrityByLifeeventId(id));
        // удалить занменитость по Id
        celebrities.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) =>
        {
            Celebrity celebrity = repo.GetCelebrityById(id); 
            if (celebrity == null)
                throw new DeleteByIdException($"Celebrity with id={id} not found");

            repo.DelCelebrity(id); 
            return Results.Ok(celebrity); 
        });
        // добавить новую знаменитость
        celebrities.MapPost("/", (IRepository repo, Celebrity celebrity) =>
        {
            repo.AddCelebrity(celebrity);           
            Celebrity added = repo.GetCelebrityById(celebrity.Id);  
            return Results.Ok(added);             
        });
        // изменить знаменитость по Id
        celebrities.MapPut("/{id:int:min(1)}", (IRepository repo, int id, Celebrity celebrity) =>
        {
            Celebrity oldCelebrity = repo.GetCelebrityById(id);
            if (oldCelebrity == null)
                throw new UpdateByIdException($"Celebrity with id={id} not found");

            repo.UpdCelebrity(id, celebrity);

            Celebrity updated = repo.GetCelebrityById(id); 
            return Results.Ok(updated);
        });
        // получить файл фотографии по имени файла (fname)
        celebrities.MapGet("/photo/{fname}", async (IOptions<CelebritiesConfig> iconfig, HttpContext context, string fname) =>
            await context.Response.SendFileAsync(Path.Combine(iconfig.Value.PhotosFolder, fname))
        );

        // ------- События (Lifeevents) ---------
        var lifeevents = app.MapGroup("api/Lifeevents");

        // все события
        lifeevents.MapGet("/", (IRepository repo) => repo.GetAllLifeevents());
        // событие по Id
        lifeevents.MapGet("/{id:int:min(1)}", (IRepository repo, int id) => repo.GetLifeevetById(id));
        // все события по Id знаменитости
        lifeevents.MapGet("/Celebrities/{id:int:min(1)}", (IRepository repo, int id) => repo.GetLifeeventsByCelebrityId(id));
        // удалить событие по Id
        lifeevents.MapDelete("/{id:int:min(1)}", (IRepository repo, int id) =>
        {
            Lifeevent lifeevent = repo.GetLifeevetById(id);
            if (lifeevent == null)
                throw new DeleteByIdException($"Lifeevent with id={id} not found");

            repo.DelLifeevent(id);
            return Results.Ok(lifeevent);
        });
        // добавить новое событие
        lifeevents.MapPost("/", (IRepository repo, Lifeevent lifeevent) =>
        {
            repo.AddLifeevent(lifeevent);           
            Lifeevent added = repo.GetLifeevetById(lifeevent.Id);  
            return Results.Ok(added);            
        });
        // изменить событие по Id
        lifeevents.MapPut("/{id:int:min(1)}", (IRepository repo, int id, Lifeevent lifeevent) =>
        {
            Lifeevent oldLifeevent = repo.GetLifeevetById(id);
            if (oldLifeevent == null)
                throw new UpdateByIdException($"Lifeevent with id={id} not found");

            repo.UpdLifeevent(id, lifeevent);

            Lifeevent updated = repo.GetLifeevetById(id);
            return Results.Ok(updated);
        });

        app.Map("/error", (HttpContext ctx) =>
        {
            Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;

            IResult rc = Results.Problem(
                detail: "Panic",
                instance: app.Environment.EnvironmentName,
                title: "ASPA006_1",
                statusCode: 500
            );

            if (ex != null)
            {
                if (ex is UpdateByIdException)
                    rc = Results.NotFound(ex.Message);
                if (ex is DeleteByIdException)
                    rc = Results.NotFound(ex.Message);
                if (ex is FoundByIdException)
                    rc = Results.NotFound(ex.Message);
                if (ex is BadHttpRequestException)
                    rc = Results.BadRequest(ex.Message);
                if (ex is SaveException)
                    rc = Results.Problem(
                        title: "ASPA006_1/SaveChanges",
                        detail: ex.Message,
                        instance: app.Environment.EnvironmentName,
                        statusCode: 500
                    );
                if (ex is AddCelebrityException)
                    rc = Results.Problem(
                        title: "ASPA006_1/AddCelebrity",
                        detail: ex.Message,
                        instance: app.Environment.EnvironmentName,
                        statusCode: 500
                    );
                if (ex is AddCelebrityConflictException)
                    rc = Results.Conflict(ex.Message);
            }

            return rc;
        });



        app.Run();
    }
}
public class UpdateByIdException : Exception
{
    public UpdateByIdException(string message) : base($"Update by Id: {message}") { }
}

public class DeleteByIdException : Exception
{
    public DeleteByIdException(string message) : base($"Delete by Id: {message}") { }
}

public class FoundByIdException : Exception
{
    public FoundByIdException(string message) : base($"Found by Id: {message}") { }
}

public class SaveException : Exception
{
    public SaveException(string message) : base($"SaveChanges error: {message}") { }
}

public class AddCelebrityException : Exception
{
    public AddCelebrityException(string message) : base($"AddCelebrityException error: {message}") { }
}

public class AddCelebrityConflictException : Exception
{
    public AddCelebrityConflictException(string message) : base(message) { }
}
