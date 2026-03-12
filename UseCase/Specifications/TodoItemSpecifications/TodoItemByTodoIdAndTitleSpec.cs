using Ardalis.Specification;
using Core.Entities.TodoAggregate;

namespace Application.Specifications.TodoItemSpecifications
{
    /// <summary>
    /// Specification để check xem TodoItem có title này đã tồn tại trong Todo hay chưa
    /// Dùng cho validation trước khi tạo mới
    /// </summary>
    public class TodoItemByTodoIdAndTitleSpec : Specification<TodoItem>
    {
        public TodoItemByTodoIdAndTitleSpec(int todoId, string title)
        {
            Query.Where(item => 
                item.TodoListId == todoId && 
                item.Title.ToLower() == title.ToLower());
        }
    }
}
