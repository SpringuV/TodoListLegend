using Application.UseCase.TodoUseCase;
using Application.DTOs;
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

        public async Task<PaginatedList<Category>> ExecuteAsync(int skip, int take, string ownerId)
        {
            // Lấy version hiện tại (mặc định 0 nếu chưa có)
            var version = await _cacheVersion.GetAsync(GetVersionKey(ownerId)); // example ver: 3
            var cacheKey = $"Category:List:{ownerId}:{skip}:{take}:v{version}";
            var countCacheKey = $"Category:Count:{ownerId}:v{version}";

            int totalCount; // totalCount có thể được cache riêng vì nó không phụ thuộc vào skip/take,
                            // chỉ phụ thuộc vào ownerId và version.
                            // Điều này giúp giảm số lượng cache key cần quản lý và tăng hiệu quả cache.
            var cachedCount = await _cacheVersion.GetAsync(countCacheKey);
            if (cachedCount is null)
            {
                totalCount = await _repository.CountAsync(new CategoryCountByOwnerSpecification(ownerId));
                await _cacheVersion.SetAsync(countCacheKey, totalCount, TimeSpan.FromMinutes(Constants.Constants.VALUE_LIST_MINUTES));
            }
            else
            {
                totalCount = cachedCount.Value;
            }

            var cachedCategories = await _cache.GetAsync(cacheKey);
            if (cachedCategories != null)
                return new PaginatedList<Category>(cachedCategories, totalCount, (skip / take) + 1, take);

            var categoriesListSpec = new CategoryFilterTodoSpecification(skip, take, ownerId);
            var categories = await _repository.ListAsync(categoriesListSpec);
            await _cache.SetAsync(cacheKey, categories, TimeSpan.FromMinutes(Constants.Constants.VALUE_LIST_MINUTES));
            return new PaginatedList<Category>(categories, totalCount, (skip / take) + 1, take);
        }
    }
}
