using System;
using System.Collections.Generic;
using System.Text;
using Ardalis.Specification;
using Core.Entities.TodoAggregate;

namespace UseCase.Specifications
{
    public sealed class TodoWithTodoItemSpecifications : Specification<Todo>
    {
        public TodoWithTodoItemSpecifications(int categoryId)
        {
            // câu lệnh này sẽ truy vấn theo kiểu
            // "Where" để lọc các Todo có CategoryId bằng với categoryId được truyền vào,
            // sau đó sử dụng "Include" để bao gồm (join) các Items liên quan đến mỗi Todo trong kết quả truy vấn.
            Query.Where(t => t.CategoryId == categoryId).Include(t => t.Items);
        }
    }

    public sealed class TodoWithTodoItemByIdSpecifications : Specification<Todo>
    {
        public TodoWithTodoItemByIdSpecifications(int todoId)
        {
            Query.Where(t => t.Id == todoId).Include(t => t.Items);
        }
    }

    public sealed class TodoWithCheckExisting : Specification<Todo>
    {
        public TodoWithCheckExisting(int categoryId, string nameTodoList)
        {
            var normalizedName = nameTodoList.ToLower();
            Query.Where(t =>
                t.CategoryId == categoryId && t.Name.ToLower() == normalizedName);
        }
    }
}
