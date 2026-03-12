using Application.Specifications;
using Application.UseCase.TodoUseCase;
using Core.Entities.Categories;
using Core.Exceptions;
using Core.Interfaces;

namespace Application.UseCase.CategoryUseCase
{
    public class DeleteCategoryUseCase : BaseUseCase<Category>
    {
        private readonly ICache<int?> _cacheVersion;

        public DeleteCategoryUseCase(
            IRepository<Category> repository,
            IAppLogger<Category> logger,
            ICache<int?> cacheVersion) : base(repository, logger)
        {
            _cacheVersion = cacheVersion;
        }

        public async Task ExecuteAsync(int categoryId)
        {
            var categorySpec = new CategoryWithIdSpecifications(categoryId);
            var categoryEntity = await _repository.FirstOrDefaultAsync(categorySpec);
            if (categoryEntity != null)
            {
                _logger.LogInformation($"Delete Category With Id: {categoryId}");
                await _repository.DeleteAsync(categoryEntity);

                // Invalidate list cache sau khi xóa
                var versionKey = ListCategoryUseCase.GetVersionKey(categoryEntity.OwnerId);
                await _cacheVersion.SetAsync(versionKey, (await _cacheVersion.GetAsync(versionKey) ?? 0) + 1);
            }
            else
            {
                throw new NotFoundException($"Category with Id: {categoryId} not found.");
            }
        }
    }
}
