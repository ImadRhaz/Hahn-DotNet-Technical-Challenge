

using TaskManager.Domain.Common; 
using TaskManager.Domain.Events;  

namespace TaskManager.Domain
{
    
    public class TaskItem : Entity
    {
        public Guid Id { get; private set; }
        
        
        public string Title { get; private set; } = null!; 
        
        public bool IsCompleted { get; private set; }

        
        private TaskItem() {}

        public TaskItem(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty.", nameof(title));
            }
            Id = Guid.NewGuid();
            Title = title;
            IsCompleted = false;
        }

        public void MarkAsCompleted()
        {
            IsCompleted = true;
            
           
            AddDomainEvent(new TaskCompletedEvent(this));
        }
    }
}