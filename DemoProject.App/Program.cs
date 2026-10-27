using DemoProject.Infrastructure.Extensions;

public class Program
{
    internal static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var configuration = builder.Configuration;

        builder.Services.AddAppServices(configuration);

        var app = builder.Build();
        app.UseAppConfiguration(configuration);
        app.Run();
    }
}

