using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Tasks.Commands.MarkTaskAsCompleted
{
    
    public class MarkTaskAsCompletedCommandHandler : IRequestHandler<MarkTaskAsCompletedCommand>
    {
        private readonly IAppDbContext _context;

        public MarkTaskAsCompletedCommandHandler(IAppDbContext context)
        {
            _context = context;
        }
        
        
        public async Task Handle(MarkTaskAsCompletedCommand request, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks.FindAsync(new object[] { request.Id }, cancellationToken);

            if (task != null)
            {
                task.MarkAsCompleted();
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}