using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Tasks.Commands.DeleteTask
{
    
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
    {
        private readonly IAppDbContext _context;

        public DeleteTaskCommandHandler(IAppDbContext context)
        {
            _context = context;
        }

       
        public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks.FindAsync(new object[] { request.Id }, cancellationToken);

            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}