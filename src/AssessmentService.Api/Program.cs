using AssessmentService.Api.Middleware;
using AssessmentService.Application.Common.Behaviours;
using AssessmentService.Domain.Interfaces;
using AssessmentService.Infrastructure.Persistence;
using AssessmentService.Infrastructure.Persistence.Repositories;
using AssessmentService.Infrastructure.Services;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console());

// EF Core InMemory
builder.Services.AddDbContext<AssessmentDbContext>(opt =>
    opt.UseInMemoryDatabase("AssessmentServiceDb"));

// Repositories
builder.Services.AddScoped<IAssessmentRepository, AssessmentRepository>();

// Services
builder.Services.AddScoped<ICitcService, MockCitcService>();
builder.Services.AddScoped<IGeoService, MockGeoService>();
builder.Services.AddScoped<ISimahService, MockSimahService>();

// MediatR + Behaviours
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<AssessmentService.Application.Commands.AssessApplicationCommand>());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<AssessmentService.Application.Validators.AssessApplicationCommandValidator>();

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "AssessmentService API", Version = "v1" });
});

// CORS
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

app.UseSerilogRequestLogging();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();

public partial class Program;
