using Application.UseCase.TodoUseCase;
using Core.Entities.Categories;
using Core.Interfaces;
using UseCase.Specifications;

namespace Application.UseCase.CategoryUseCase
{
    public class ListCategoryUseCase : BaseUseCase<Category>
    {
        private readonly ICache<List<Category>> _cache;
        private readonly ICache<int?> _cacheVersion;  // int? → null = chưa có version

        public ListCategoryUseCase(
            IRepository<Category> repository,
            IAppLogger<Category> logger,
            ICache<List<Category>> cache,
            ICache<int?> cacheVersion) : base(repository, logger)
        {
            _cache = cache;
            _cacheVersion = cacheVersion;
        }

        // Version key được dùng chung với Create/Delete để invalidate cache.
        // Khi Create hoặc Delete gọi IncrementVersionAsync() → version tăng lên
        // → cache key mới không khớp cache cũ → tự động query DB lại.
        public static string GetVersionKey(string ownerId) => $"Category:List:Version:{ownerId}";

        public async Task<List<Category>> ExecuteAsync(int skip, int take, string ownerId)
        {
            // Lấy version hiện tại (mặc định 0 nếu chưa có)
            var version = await _cacheVersion.GetAsync(GetVersionKey(ownerId));
            var cacheKey = $"Category:List:{ownerId}:{skip}:{take}:v{version}";

            var cachedCategories = await _cache.GetAsync(cacheKey);
            if (cachedCategories != null)
                return cachedCategories;

            var categoriesListSpec = new CategoryFilterTodoSpecification(skip, take, ownerId);
            var categories = await _repository.ListAsync(categoriesListSpec);
            await _cache.SetAsync(cacheKey, categories, TimeSpan.FromMinutes(Constants.Constants.VALUE_LIST_MINUTES));
            return categories;
        }
    }
}
