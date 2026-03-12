using Core.Interfaces;

namespace Core.Entities.TodoAggregate
{
    // TodoItem là Aggregate Root riêng để tránh load 100k items khi CRUD
    // Validate trùng title bằng query DB, không load toàn bộ collection
    public class TodoItem : BaseEntity, IAggregateRoot
    {
        public string Title { get; private set; }
        public string Description { get; private set; }
        public bool IsCompleted { get; private set; }

        public int TodoListId { get; private set; }
        public Todo Todo { get; private set; } = null!; // navigation property

        private TodoItem() { } // EF Core constructor

        public TodoItem(int todoListId, string title, string description, bool isCompleted = false)
        {
            TodoListId = todoListId;
            Title = title;
            Description = description;
            IsCompleted = isCompleted;
        }

        public void MarkAsCompleted()
        {
            IsCompleted = true;
        }

        public void UpdateTitle(string title)
        {
            Title = title;
        }

        public void UpdateDescription(string description)
        {
            Description = description;
        }
    }
}
