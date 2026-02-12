using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using SistemaDeTarefas.Data;
using SistemaDeTarefas.Repositorios;
using System.Text.Json.Serialization;

namespace SistemaDeTarefas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers
            builder.Services.AddControllers();

            // JSON
            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.TypeInfoResolverChain.Insert(
                    0, AppJsonSerializerContext.Default);
            });

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "API de Tarefas",
                    Description = "API Minimal para gerenciar tarefas"
                });
            });

            // Banco de dados
            builder.Services.AddEntityFrameworkSqlServer()
                .AddDbContext<SistemaTarefasDBContex>(options =>
                    options.UseSqlServer(
                        builder.Configuration.GetConnectionString("DataBase"))
                );

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("PermitirTudo", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // DI
            builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();

            var app = builder.Build();

            // Swagger
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Tarefas V1");
                c.RoutePrefix = string.Empty;
            });

            // 🔥 ORDEM CORRETA
            app.UseRouting();
            app.UseCors("PermitirTudo");

            app.UseAuthorization();

            // Controllers
            app.MapControllers();

            // ------------------------
            // Minimal API /todos
            // ------------------------
            Todo[] sampleTodos =
            {
                new(1, "Walk the dog"),
                new(2, "Do the dishes", DateOnly.FromDateTime(DateTime.Now)),
                new(3, "Do the laundry", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
                new(4, "Clean the bathroom"),
                new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
            };

            var todosApi = app.MapGroup("/todos");

            todosApi.MapGet("/", () => sampleTodos)
                    .WithName("GetTodos");

            todosApi.MapGet("/{id}",
                Results<Ok<Todo>, NotFound> (int id) =>
                    sampleTodos.FirstOrDefault(t => t.Id == id) is { } todo
                        ? TypedResults.Ok(todo)
                        : TypedResults.NotFound()
            ).WithName("GetTodoById");

            // 🚀 SEMPRE POR ÚLTIMO
            app.Run();
        }
    }

    public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);

    [JsonSerializable(typeof(Todo[]))]
    internal partial class AppJsonSerializerContext : JsonSerializerContext
    {
    }
}
