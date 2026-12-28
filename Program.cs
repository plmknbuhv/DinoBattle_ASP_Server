using GameServer.Data;
using GameServer.Entities;
using GameServer.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);  // 서버의 설정과 기능을 준비할 객체를 생성

builder.Services.AddControllers();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "DinoBattle Server";
        document.Info.Version = "0.0.1";
        document.Info.Description = "DinoBattle REST API";
        return Task.CompletedTask;
    });
});

string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 46)));
});

builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();  // 준비한 구성을 바탕으로 웹 애플리케이션 객체를 생성

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "DinoBattleServer");
    });
}

app.UseHttpsRedirection();

app.MapGet("/", () => "DinoBattleServer is running.");

app.MapControllers();

app.Run();