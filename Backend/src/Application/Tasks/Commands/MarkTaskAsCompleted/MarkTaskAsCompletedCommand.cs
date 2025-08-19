using MediatR;

namespace TaskManager.Application.Tasks.Commands.MarkTaskAsCompleted 
{
    public record MarkTaskAsCompletedCommand(Guid Id) : IRequest;
}