using MediatR;
using TaskManager.Domain;

namespace TaskManager.Application.Tasks.Queries.GetTasks {
public record GetTasksQuery() : IRequest<List<TaskItem>>;

}