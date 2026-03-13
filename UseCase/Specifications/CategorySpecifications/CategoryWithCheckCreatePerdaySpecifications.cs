using System;
using System.Collections.Generic;
using System.Text;
using Ardalis.Specification;
using Core.Entities.Categories;

namespace Application.Specifications
{
    public class CategoryWithCheckCreatePerdaySpecifications: Specification<Category>
    {
        public CategoryWithCheckCreatePerdaySpecifications(string ownerId, DateTime startUtc, DateTime endUtc)
        {
            Query.Where(c => c.OwnerId == ownerId && c.CreatedAt >= startUtc && c.CreatedAt < endUtc);
        }
    }
}
