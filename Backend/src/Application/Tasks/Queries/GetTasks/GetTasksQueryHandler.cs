
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain;
using System.Collections.Generic; 
using System.Threading;           
using System.Threading.Tasks;     

namespace TaskManager.Application.Tasks.Queries.GetTasks{
public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, List<TaskItem>>
{
    private readonly IAppDbContext _context;

    public GetTasksQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
      
        return await _context.Tasks.ToListAsync(cancellationToken);
    }
}
}