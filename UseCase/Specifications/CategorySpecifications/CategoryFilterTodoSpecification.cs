using System;
using System.Collections.Generic;
using System.Text;
using Ardalis.Specification;
using Core.Entities.Categories;

namespace UseCase.Specifications
{
    public class CategoryFilterTodoSpecification : Specification<Category>
    {
        public CategoryFilterTodoSpecification(int skip, int take, string ownerId) : base()
        {
            // "Nếu ownerId null/rỗng thì bỏ qua điều kiện (lấy tất cả), nếu có giá trị thì lọc theo ownerId" —
            // đúng với pattern của CatalogFilterPaginatedSpecification:
            if (take == 0)
            {
                take = int.MaxValue;
            }
            Query.Where(c => c.OwnerId == ownerId).Skip(skip).Take(take);
        }
    }
}
