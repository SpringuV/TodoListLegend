using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Exceptions
{
    public class CategoriesNotFoundException : Exception
    {
        public CategoriesNotFoundException(int categoriesId) : base($"No categories found with id: {categoriesId}") { }
    }
}
