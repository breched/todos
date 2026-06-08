using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TodoApi.Data;
using TodoApi.Extensions;
using TodoApi.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddTodoPersistence(builder.Configuration)
    .AddTodoApplicationServices(builder.Configuration)
    .AddTodoAuthentication(builder.Configuration)
    .AddTodoCors(builder.Configuration)
    .AddTodoControllers()
    .AddTodoOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsRelational())
        db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithOpenApiRoutePattern("/openapi/{documentName}.json");
        options.AddPreferredSecuritySchemes("Bearer");
    });
}

app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseHttpsRedirection();
app.UseCors(ServiceCollectionExtensions.CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
