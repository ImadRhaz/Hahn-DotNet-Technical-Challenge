using MediatR;
using TaskManager.Application.Interfaces;

public record CreateTaskCommand(string Title) : IRequest<Guid>;