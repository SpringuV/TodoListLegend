using Application.Specifications.TodoItemSpecifications;
using Core.Entities.TodoAggregate;
using Core.Interfaces;

namespace Application.UseCase.TodoUseCase
{
    public class ListTodoItemUseCase : BaseUseCase<TodoItem>
    {
        private readonly ICache<List<TodoItem>> _cache;
        private readonly ICache<int?> _cacheVersion;
        public ListTodoItemUseCase(IRepository<TodoItem> repository, IAppLogger<TodoItem> logger, ICache<List<TodoItem>> cache, ICache<int?> cacheVersion) : base(repository, logger)
        {
            _cache = cache;
            _cacheVersion = cacheVersion;
        }
        // Version key được dùng chung với Create/Delete để invalidate cache.
        // Khi Create hoặc Delete gọi IncrementVersionAsync() → version tăng lên
        // → cache key mới không khớp cache cũ → tự động query DB lại.
        public static string GetVersionTodoListKey(int todoId) => $"Todo:List:Version:{todoId}";
        public async Task<List<TodoItem>> ExecuteAsync(int todoId)
        {
            var version = await _cacheVersion.GetAsync(GetVersionTodoListKey(todoId));
            var cacheKey = $"Todo:List:{todoId}:Version:v{version}";
            var cachedData = await _cache.GetAsync(cacheKey);
            if (cachedData is not null)
            {
                return cachedData;
            }

            var todoItemsSpec = new TodoItemByTodoIdSpec(todoId);
            var todoItemsEntity = await _repository.ListAsync(todoItemsSpec); // listAsync sẽ trả về List<TodoItem>
            // set cache
            await _cache.SetAsync(cacheKey, todoItemsEntity, TimeSpan.FromMinutes(Constants.Constants.VALUE_LIST_MINUTES));
            return todoItemsEntity;
        }
    }
}
