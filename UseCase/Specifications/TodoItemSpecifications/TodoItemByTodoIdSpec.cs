using Ardalis.Specification;
using Core.Entities.TodoAggregate;

namespace Application.Specifications.TodoItemSpecifications
{
    /// <summary>
    /// Specification để lấy tất cả TodoItems thuộc một Todo cụ thể
    /// </summary>
    public class TodoItemByTodoIdSpec : Specification<TodoItem>
    {
        public TodoItemByTodoIdSpec(int todoId)
        {
            Query.Where(item => item.TodoListId == todoId); // lấy ra tất cả TodoItem có TodoListId bằng todoId truyền vào
        }
    }
}
