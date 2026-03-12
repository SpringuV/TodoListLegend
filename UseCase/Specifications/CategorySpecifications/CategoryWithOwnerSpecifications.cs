using Ardalis.Specification;
using Core.Entities.Categories;

namespace Application.Specifications
{
    public class CategoryWithOwnerSpecifications: Specification<Category>
    {
        public CategoryWithOwnerSpecifications(string ownerId)
        {
            Query.Where(c => c.OwnerId == ownerId).Include(i => i.Items);
        }
    }
}
