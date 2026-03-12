using Application.Specifications.TodoSpecificaitons;
using Core.Entities.TodoAggregate;
using Core.Interfaces;
using Core.Exceptions;

namespace Application.UseCase.TodoUseCase
{
    /// <summary>
    /// Bulk update t?t c? TodoItems thành completed (không load vào RAM)
    /// </summary>
    public class MarkAllCompleteUseCase : BaseUseCase<Todo>
    {
        private readonly IRepository<TodoItem> _todoItemRepository;

        public MarkAllCompleteUseCase(
            IRepository<Todo> repository,
            IAppLogger<Todo> logger,
            IRepository<TodoItem> todoItemRepository)
            : base(repository, logger)
        {
            _todoItemRepository = todoItemRepository;
        }

        /// <summary>
        /// Ðánh d?u t?t c? TodoItems thu?c Todo này là completed.
        /// Dùng bulk update, không load items vào RAM.
        /// </summary>
        public async Task<int> ExecuteAsync(int todoId)
        {
            // 1. Ki?m tra Todo có t?n t?i không (không load Items)
            var todoSpec = new TodoByIdSpec(todoId);
            var todoExists = await _repository.AnyAsync(todoSpec);

            if (!todoExists)
            {
                _logger.LogError($"Todo with id: {todoId} not found.");
                throw new NotFoundException($"Todo with id: {todoId} not found.");
            }

            // 2. Bulk update t?t c? items thu?c Todo này (1 query, không load vào RAM)
            // SQL: UPDATE TodoItems SET IsCompleted = 1 WHERE TodoListId = @todoId AND IsCompleted = 0
            var updatedCount = await _todoItemRepository.ExecuteUpdateAsync(
                predicate: i => i.TodoListId == todoId && !i.IsCompleted,
                propertySelector: i => i.IsCompleted,
                newValue: true
            );

            _logger.LogInformation($"Marked {updatedCount} items as completed in Todo {todoId}.");
            return updatedCount;
        }
    }
}
