using DAL003;
using Microsoft.Extensions.FileProviders;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();


        app.UseStaticFiles(new StaticFileOptions()
        {
            FileProvider = new PhysicalFileProvider(
                "C:\\Users\\vlad\\source\\repos\\ASPA3\\DAL003\\Celebrities"),
            RequestPath = "/Photo",
            
            OnPrepareResponse = ctx =>
            {
                ctx.Context.Response.Headers.Append("Content-Disposition", "attachment");
            }      
        });

        app.UseDirectoryBrowser(new DirectoryBrowserOptions()
        {
            FileProvider = new PhysicalFileProvider(
                "C:\\Users\\vlad\\source\\repos\\ASPA3\\DAL003\\Celebrities"),
            RequestPath = "/Photo"
        });


        Repository.JSONFileName = "Celebrities.json";
        using (IRepository repository = Repository.Create("Celebrities"))
        {

            app.MapGet("/Celebrities", () => repository.getAllCelebrities());
            app.MapGet("/Celebrities/{id:int}", (int id ) => repository.getCelebrityById(id));
            app.MapGet("/Celebrities/BySurname/{surname}", (string surname) => repository.getCelebritiesBySurname(surname));
            app.MapGet("/Celebrities/PhotoPathById/{id:int}", (int id) => repository.getPhotoPathById(id));

            app.MapGet("/", () => "Hello World!");

            app.Run();
        }

       
    }
}