using Microsoft.EntityFrameworkCore;
using PersonRegistration.API.Data;
using PersonRegistration.API.Extensions;
using PersonRegistration.API.Middleware;
using PersonRegistration.API.Services;

public partial class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();

        // Configure services
        builder.Services.ConfigureDatabase(builder.Configuration);
        builder.Services.ConfigureServices();
        builder.Services.ConfigureJwtAuthentication(builder.Configuration);
        builder.Services.ConfigureSwagger();
        builder.Services.ConfigureApiVersioning();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Person Registration API v1");
                c.SwaggerEndpoint("/swagger/v2/swagger.json", "Person Registration API v2");
            });
        }

        app.UseHttpsRedirection();

        // Configure CORS
        app.UseCors("AllowReactApp");

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseJwtMiddleware();

        app.MapControllers();

        // Seed database
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            context.Database.EnsureCreated();
        }

        app.Run();
    }
}



