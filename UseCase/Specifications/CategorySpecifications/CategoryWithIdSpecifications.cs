using Ardalis.Specification;
using Core.Entities.Categories;

namespace Application.Specifications
{
    public class CategoryWithIdSpecifications: Specification<Category>
    {
        public CategoryWithIdSpecifications(int categoryId)
        {
            Query.Where(c => c.Id == categoryId);
        }
    }
}
