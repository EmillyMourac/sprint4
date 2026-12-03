using AlunoApi.Services;
using Aluno.Repositories;
using biblioteca.Data;
using LivroApi.Services;
using Livro.Repositories;

WebApplicationBuilder builder =
    WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(
                "http://127.0.0.1:5500",
                "http://localhost:5500"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<ConexaoBanco>();
builder.Services.AddScoped<AlunoRepository>();
builder.Services.AddScoped<AlunoService>();
builder.Services.AddScoped<LivroRepository>();
builder.Services.AddScoped<LivroService>();


await using WebApplication app = builder.Build();

app.UseCors("Frontend");

app.MapControllers();

app.Run();
