using Core.Interfaces;
using Core.Entities.Categories;
using Core.Exceptions;

namespace Core.Entities.TodoAggregate
{
    public class Todo : BaseEntity, IAggregateRoot
    {
        public ICollection<TodoItem> Items { get; private set; } = null!; // null! để tránh lỗi null reference khi truy cập vào collection trước khi nó được khởi tạo.
        public string Name { get; private set; } = null!; // null! để tránh lỗi null reference khi truy cập vào Name trước khi nó được khởi tạo.
        public int CategoryId { get; private set; } // ← FK: cột thật trong DB (int)
        public Category Category { get; private set; } = null!; // ← Navigation: không có cột trong DB
                                                                //chỉ là "cửa sổ" để C# đọc dữ liệu
        private Todo() { } // EF Core

        public Todo(int categoryId, string name)
        {
            CategoryId = categoryId;
            Name = name;
            Items = new List<TodoItem>();
        }

        // Collection navigation cho EF Core (không dùng trực tiếp trong code, dùng Specification để query)
    }
}
