using Application.Specifications;
using Application.UseCase.TodoUseCase;
using Core.Entities.Categories;
using Core.Exceptions;
using Core.Interfaces;
using Domain.Exceptions;
using Domain.Extensions;

namespace Application.UseCase.CategoryUseCase
{
    public class CreateCategoryUseCase : BaseUseCase<Category>
    {
        private readonly ICache<int?> _cache;  // int? → GetAsync trả null (chưa cache) hoặc int (có giá trị)

        public CreateCategoryUseCase(IRepository<Category> repository, IAppLogger<Category> logger, ICache<int?> cache) :
            base(repository, logger)
        {
            _cache = cache;
        }

        public async Task<Category> ExecuteAsync(string ownerId, string categoryName, string description)
        {
            var (startUtc, endUtc, vietNamNow) = DateTime.UtcNow.GetVietNamDayRangeUtc();
            string cacheKey = $"Category:Count:User:{ownerId}:Day:{vietNamNow:dd-MM-yyyy}";

            // count from cache
            // GetAsync trả về null khi key không tồn tại → dùng null check thay vì GetAsync + ExistsAsync
            var cachedCount = await _cache.GetAsync(cacheKey);
            int totalCountToday;
            if (cachedCount is null)
            {
                var categoryCountDaySpec = new CategoryWithCheckCreatePerdaySpecifications(ownerId, startUtc, endUtc);
                totalCountToday = await _repository.CountAsync(categoryCountDaySpec);
                await _cache.SetAsync(cacheKey, totalCountToday,
                    TimeSpan.FromDays(Constants.Constants.VALUE_COUNT_PERDAY_CREATE_TODO_DAY));
            }
            else
            {
                totalCountToday = cachedCount.Value;
            }

            if (totalCountToday > Constants.Constants.MAX_VALUE_CREATE_PERDAY)
            {
                _logger.LogWarning(
                    $"Create exceed has reached the daily limit of {Constants.Constants.MAX_VALUE_CREATE_PERDAY} category. Cannot create more todos for today.");
                throw new ExceedException(
                    $"You have reached the daily limit of {Constants.Constants.MAX_VALUE_CREATE_PERDAY} categories. Cannot create more todos for today.");
            }

            // check trùng tên
            var categoryWithNameSpec = new CategoryWithNameSpecifications(ownerId, categoryName);
            var cateEntity = await _repository.FirstOrDefaultAsync(categoryWithNameSpec);
            if (cateEntity != null)
            {
                _logger.LogError($"Already existing with Name: {categoryName}, please choice another Name.");
                throw new ExistingException($"Already existing with Name: {categoryName}, please choice another Name.");
            }

            var categoryEntity = new Category(ownerId, categoryName, description);
            await _repository.AddAsync(categoryEntity);

            // Cập nhật count cache
            await _cache.SetAsync(cacheKey, totalCountToday + 1,
                TimeSpan.FromDays(Constants.Constants.VALUE_COUNT_PERDAY_CREATE_TODO_DAY));

            // Invalidate list cache: tăng version → các cache key cũ không còn khớp nữa
            // ?? 0 gộp GetAsync + null check: null (chưa có) → bắt đầu từ 0, có rồi → lấy value
            var versionKey = ListCategoryUseCase.GetVersionKey(ownerId);
            await _cache.SetAsync(versionKey, (await _cache.GetAsync(versionKey) ?? 0) + 1);

            return categoryEntity;
        }
    }
}
