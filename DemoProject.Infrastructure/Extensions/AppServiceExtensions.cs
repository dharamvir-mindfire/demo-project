using Asp.Versioning.ApiExplorer;
using DemoProject.Database;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DemoProject.Infrastructure.Extensions;

public static class AppServiceExtensions
{
    public static IApplicationBuilder UseAppConfiguration(this IApplicationBuilder app, IConfiguration configuration, IBackgroundJobClient? backgroundJobs = null)
    {
        if (app is not WebApplication webApp)
            throw new InvalidOperationException("App configuration can only be used with WebApplication.");

        using (var scope = app.ApplicationServices.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        }

        app.UseOpenApi();
        app.UseHangfireDashboard();

        var provider = app.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();
        app.UseSwaggerUi(options =>
        {
            options.Path = "/swagger";
            options.DocumentPath = "/swagger/{documentName}/swagger.json";
            options.DocExpansion = "list";
            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerRoutes.Add(new NSwag.AspNetCore.SwaggerUiRoute(
                    name: description.GroupName.ToUpperInvariant(),
                    url: $"/swagger/{description.GroupName}/swagger.json"
                ));
            }
        });
        webApp.UseCors("MyPolicy");
        app.UseDefaultFiles();
        app.UseStaticFiles();
        webApp.UseAuthentication();
        webApp.UseAuthorization();
        webApp.MapControllers();
        webApp.MapFallbackToFile("index.html");

        return app;
    }
}
