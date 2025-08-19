using MediatR;
using System;
using TaskManager.Domain;

namespace TaskManager.Application.Tasks.Queries.GetTaskById 
{
    public record GetTaskByIdQuery(Guid Id) : IRequest<TaskItem?>;
}