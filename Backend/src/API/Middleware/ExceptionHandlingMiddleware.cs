 using FluentValidation;
 using System.Net;
 using System.Text.Json;

 namespace TaskManager.API.Middleware
 {
     public class ExceptionHandlingMiddleware
     {
         private readonly RequestDelegate _next;

         public ExceptionHandlingMiddleware(RequestDelegate next)
         {
             _next = next;
         }

         public async Task InvokeAsync(HttpContext context)
         {
             try
             {
                 await _next(context);
             }
             catch (Exception ex)
             {
                 await HandleExceptionAsync(context, ex);
             }
         }

         private static Task HandleExceptionAsync(HttpContext context, Exception exception)
         {
             context.Response.ContentType = "application/json";
             
             // Si c'est une erreur de validation de FluentValidation...
             if (exception is ValidationException validationException)
             {
                 context.Response.StatusCode = (int)HttpStatusCode.BadRequest; // 400
                 // On crée une réponse JSON propre avec les erreurs...
                 var errors = validationException.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
                 return context.Response.WriteAsync(JsonSerializer.Serialize(new { errors }));
             }

             // Pour toutes les autres exceptions...
             context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500
             return context.Response.WriteAsync(JsonSerializer.Serialize(new { error = "Une erreur inattendue est survenue." }));
         }
     }
 }
 