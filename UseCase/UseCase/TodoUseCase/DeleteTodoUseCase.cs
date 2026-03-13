using Core.Entities.TodoAggregate;
using Core.Exceptions;
using Core.Interfaces;

namespace Application.UseCase.TodoUseCase
{
    public class DeleteTodoUseCase : BaseUseCase<Todo>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICache<int?> _cacheVersion;
        public DeleteTodoUseCase(IRepository<Todo> repository, IAppLogger<Todo> logger, IUnitOfWork unitOfWork, ICache<int?> cacheVersion) : base(repository, logger)
        {
            _unitOfWork = unitOfWork;
            _cacheVersion = cacheVersion;
        }

        public async Task ExecuteAsync(int todoId)
        {
            var todo = await _repository.GetByIdAsync(todoId);
            if (todo == null) 
            { 
                throw new NotFoundException($"Todo with id {todoId} not found.");
            }
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await _repository.DeleteAsync(todo);
            });
            var cacheKey = ListTodoItemUseCase.GetVersionTodoListKey(todoId);
            await _cacheVersion.RemoveAsync(cacheKey);
        }
    }
}
