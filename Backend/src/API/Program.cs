using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Common.Behaviors;
using TaskManager.Application.Interfaces;
using TaskManager.API.Middleware;
using TaskManager.Infrastructure.Persistence;
using TaskManager.Infrastructure.Persistence.Interceptors; 




var builder = WebApplication.CreateBuilder(args);



// 1. Configurer les services de l'API (Controllers, Swagger)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// AJOUT DE LA CONFIGURATION CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", builder =>
    {
        builder.WithOrigins("http://localhost:3000") 
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

// Enregistre notre interceptor pour qu'il puisse être injecté
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();

// Configure le DbContext pour qu'il utilise l'interceptor
builder.Services.AddDbContext<AppDbContext>((sp, options) =>
{
    // Récupère l'interceptor depuis le conteneur de services
    var interceptor = sp.GetRequiredService<DispatchDomainEventsInterceptor>();
    
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .AddInterceptors(interceptor); // Ajoute l'interceptor à EF Core
});

// Fait le lien entre l'interface IAppDbContext et sa classe concrète AppDbContext
builder.Services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

// 3. Configurer la couche Application (Validation, MediatR, Pipeline)
// Enregistre tous les validateurs depuis le projet Application
builder.Services.AddValidatorsFromAssembly(typeof(TaskManager.Application.Interfaces.IAppDbContext).Assembly);

// Enregistre MediatR et ses handlers
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(TaskManager.Application.Interfaces.IAppDbContext).Assembly));
    
// Enregistre notre pipeline de validation personnalisé pour MediatR
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));



var app = builder.Build();

// Configure le middleware d'exception en premier pour attraper toutes les erreurs
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure le reste du pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Utilise la politique CORS que nous venons de définir
app.UseCors("AllowReactApp");

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();