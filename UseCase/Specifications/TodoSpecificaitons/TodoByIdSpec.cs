using Ardalis.Specification;
using Core.Entities.TodoAggregate;

namespace Application.Specifications.TodoSpecificaitons
{
    /// <summary>
    /// Specification để check xem Todo có tồn tại không (chỉ check, không load Items)
    /// </summary>
    public class TodoByIdSpec : Specification<Todo>
    {
        public TodoByIdSpec(int todoId)
        {
            Query.Where(todo => todo.Id == todoId);
        }
    }
}
