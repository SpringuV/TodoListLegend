using Application.UseCase.TodoUseCase;
using Core.Entities.TodoAggregate;
using Core.Exceptions;
using Core.Interfaces;

namespace Application.UseCase.TodoItemUseCase
{
    public class DeleteTodoItemUseCase : BaseUseCase<TodoItem>
    {
        private readonly ICache<int?> _versionCache;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTodoItemUseCase(
            IRepository<TodoItem> repository,
            IAppLogger<TodoItem> logger,
            ICache<int?> versionCache,
            IUnitOfWork unitOfWork) : base(repository, logger)
        {
            _versionCache = versionCache;
            _unitOfWork = unitOfWork;
        }

        public async Task ExecuteAsync(int todoItemId)
        {
            var todoItem = await _repository.GetByIdAsync(todoItemId);
            if (todoItem == null)
            {
                _logger.LogWarning($"TodoItem with Id: {todoItemId} not found.");
                throw new NotFoundException($"TodoItem with Id: {todoItemId} not found.");
            }

            var todoListId = todoItem.TodoListId;
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await _repository.DeleteAsync(todoItem);
            });

            // thêm version key
            var versionKey = ListTodoItemUseCase.GetVersionTodoListKey(todoListId);
            await _versionCache.SetAsync(versionKey, (await _versionCache.GetAsync(versionKey) ?? 0) + 1);
        }
    }
}
