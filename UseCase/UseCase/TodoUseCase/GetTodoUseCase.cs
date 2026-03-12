using Core.Entities.TodoAggregate;
using Core.Interfaces;
using Core.Exceptions;
using UseCase.Specifications;

namespace Application.UseCase.TodoUseCase
{
    public class GetTodoUseCase: BaseUseCase<Todo>
    {
        private readonly ICache<Todo> _cache;

        public GetTodoUseCase(IRepository<Todo> repository, IAppLogger<Todo> logger, ICache<Todo> cache): base(repository, logger)
        {
            _cache = cache;
        }

        public async Task<Todo> ExecuteAsync(int todoId)
        {
            var cacheKey = $"Todos:{todoId}";
            var todoList = await _cache.GetAsync(cacheKey);
            if (todoList != null) return todoList;
            // query db
            var todoSpec = new TodoWithTodoItemByIdSpecifications(todoId);
            var todoEntity = await _repository.FirstOrDefaultAsync(todoSpec);
            todoList = todoEntity ?? throw new NotFoundException($"Todo with Id: {todoId} not found.");
            await _cache.SetAsync(cacheKey, todoList, TimeSpan.FromMinutes(Constants.Constants.VALUE_LIST_MINUTES));
            return todoList ;
        }
    }
}
