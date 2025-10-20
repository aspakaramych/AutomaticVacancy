using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using VacancyManageService.Application.Commands;
using VacancyManageService.Application.Handlers;
using VacancyManageService.Application.Interfaces;
using VacancyManageService.Application.Queries;
using VacancyManageService.Infrastructure.Caching;
using VacancyManageService.Infrastructure.Messaging;
using VacancyManageService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<VacancyDbContext>(opt =>
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IVacancyRepository, VacancyRepository>();

builder.Services.AddSingleton<ICacheService>(sp =>
{
    var redisConn = builder.Configuration.GetConnectionString("RedisConnection") ?? throw new InvalidOperationException("Redis string not found");
    return new RedisCacheService(redisConn);
});

var rabbitMqConfig = builder.Configuration.GetSection("RabbitMQ");
var connService = new RabbitMqConnectionService(
    rabbitMqConfig["HostName"]!,
    rabbitMqConfig["UserName"]!,
    rabbitMqConfig["Password"]!);
builder.Services.AddSingleton(connService);
builder.Services.AddHostedService(sp => sp.GetRequiredService<RabbitMqConnectionService>());
builder.Services.AddSingleton<IMessageProducer, RabbitMqProducer>();

builder.Services.AddScoped<CreateVacancyCommand>();
builder.Services.AddScoped<ActivateVacancyCommandHandler>();
builder.Services.AddScoped<GetVacancyQueryHandler>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapControllers();

app.Run();