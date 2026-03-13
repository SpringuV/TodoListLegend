using Ardalis.Specification;
using Core.Entities.Categories;

namespace Application.Specifications
{
    public class CategoryWithNameSpecifications: Specification<Category>
    {
        public CategoryWithNameSpecifications(string ownerId, string name)
        {
            var normalizedName = name.ToLower();
            Query.Where(c => c.OwnerId == ownerId && c.Name.ToLower() == normalizedName);
        }
    }
}
