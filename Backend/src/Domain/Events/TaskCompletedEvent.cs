
using TaskManager.Domain.Common;

namespace TaskManager.Domain.Events
{
    public class TaskCompletedEvent : DomainEvent
    {
        public TaskItem Task { get; }

        public TaskCompletedEvent(TaskItem task)
        {
            Task = task;
        }
    }
}