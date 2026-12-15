using DemoProject.Infrastructure.Extensions;
using Hangfire;

public class Program
{
    internal static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var configuration = builder.Configuration;

        builder.Services.AddAppServices(configuration);

        var app = builder.Build();
        app.UseAppConfiguration(configuration); app.MapGet("/start-job", (IBackgroundJobClient backgroundJobs) =>
        {
            backgroundJobs.Enqueue(() => Console.WriteLine("Hello world from Hangfire!"));
            return "Job enqueued!";
        });
        app.Run();
    }
}

