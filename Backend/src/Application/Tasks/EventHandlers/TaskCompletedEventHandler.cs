
using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;
using TaskManager.Application.Common.Models; 
using TaskManager.Domain.Events;

namespace TaskManager.Application.Tasks.EventHandlers
{
    
    public class TaskCompletedEventHandler : INotificationHandler<DomainEventNotification<TaskCompletedEvent>>
    {
        private readonly ILogger<TaskCompletedEventHandler> _logger;

        public TaskCompletedEventHandler(ILogger<TaskCompletedEventHandler> logger)
        {
            _logger = logger;
        }

        
        public Task Handle(DomainEventNotification<TaskCompletedEvent> notification, CancellationToken cancellationToken)
        {
            
            var domainEvent = notification.DomainEvent;

            _logger.LogInformation($"DOMAIN EVENT: La tâche '{domainEvent.Task.Title}' ({domainEvent.Task.Id}) a été marquée comme terminée.");
            
            return Task.CompletedTask;
        }
    }
}