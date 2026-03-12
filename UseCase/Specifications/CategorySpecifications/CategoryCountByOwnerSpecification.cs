using Ardalis.Specification;
using Core.Entities.Categories;

namespace UseCase.Specifications
{
    public class CategoryCountByOwnerSpecification : Specification<Category>
    {
        public CategoryCountByOwnerSpecification(string ownerId)
        {
            Query.Where(c => c.OwnerId == ownerId);
        }
    }
}
