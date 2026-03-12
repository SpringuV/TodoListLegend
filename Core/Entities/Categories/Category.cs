using Core.Entities.TodoAggregate;
using Core.Interfaces;

namespace Core.Entities.Categories
{
    public class Category: BaseEntity, IAggregateRoot
    {
        public string Name { get; private set; } = null!;
        public string OwnerId { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public ICollection<Todo> Items { get; private set; } = null!;

        private Category() { } // EF Core
        public Category(string ownerId,string name, string description)
        {
            OwnerId = ownerId;
            Name = name;
            Description = description;
            Items = new List<Todo>();
        }

        public void UpdateName(string name)
        {
            Name = name;
        }

        public void SetOwnerId(string ownerId)
        {
            OwnerId = ownerId;
        }
        public void UpdateDescription(string description)
        {
            Description = description;
        }
    }
}
