using Ardalis.Specification;
using Core.Entities.TodoAggregate;

namespace Application.Specifications
{
    public class TodoWithCheckCreatePerdaySpecifications: Specification<Todo>
    {
        public TodoWithCheckCreatePerdaySpecifications(int categoryId, DateTime startUtc, DateTime endUtc)
        {
            // Câu lệnh này sẽ truy vấn các Todo có CategoryId bằng với categoryId được truyền vào
            // và có CreatedDate nằm trong khoảng từ đầu ngày đến cuối ngày của date được truyền vào.
            Query.Where(t => t.CategoryId == categoryId && t.CreatedAt >= startUtc && t.CreatedAt < endUtc);
        }
    }
}
