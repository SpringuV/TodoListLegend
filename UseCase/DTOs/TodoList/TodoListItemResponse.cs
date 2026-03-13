using Core.Entities.TodoAggregate;

namespace Application.DTOs.TodoList
{
    public class TodoListItemResponse
    {
        public int CategoryId { get; private set; } // prWivate set để chỉ có thể gán giá trị thông qua constructor
        public List<TodoItemResponse> TodoItems { get; private set; } // private set để chỉ có thể gán giá trị thông qua constructor

        public TodoListItemResponse(int categoryId, List<TodoItemResponse> todoItems)
        {
            CategoryId = categoryId;
            TodoItems = todoItems;
        }
    }
}
