using Ardalis.Specification;
using Core.Entities.Categories;

namespace UseCase.Specifications
{
    // Spec chỉ để check duplicate — không include
    public sealed class CategoryByOwnerAndNameSpec : Specification<Category>
    {
        public CategoryByOwnerAndNameSpec(string ownerId, string name)
        {
            Query.Where(c => c.OwnerId == ownerId &&
                             c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }

    // Spec để load category kèm items — có include
    public sealed class CategoryWithTodoSpecifications : Specification<Category>
    {
        public CategoryWithTodoSpecifications(string ownerId)
        {
            Query.Where(c => c.OwnerId == ownerId).Include(c => c.Items);
        }
    }

}
