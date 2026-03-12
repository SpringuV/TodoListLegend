using Application.Specifications.TodoSpecificaitons;
using Core.Entities.TodoAggregate;
using Core.Exceptions;
using Core.Interfaces;

namespace Application.UseCase.TodoUseCase
{
    /// <summary>
    /// Bulk delete tất cả TodoItems đã completed (không load vào RAM)
    /// </summary>
    public class DeleteAllTodoItemsCompleteUseCase : BaseUseCase<Todo>
    {
        private readonly IRepository<TodoItem> _todoItemRepository;

        public DeleteAllTodoItemsCompleteUseCase(
            IRepository<Todo> repository, 
            IAppLogger<Todo> logger,
            IRepository<TodoItem> todoItemRepository) 
            : base(repository, logger)
        {
            _todoItemRepository = todoItemRepository;
        }

        /// <summary>
        /// Xóa tất cả TodoItems đã completed thuộc Todo này.
        /// Dùng bulk delete, không load items vào RAM.
        /// </summary>
        public async Task<int> ExecuteAsync(int todoId)
        {
            // 1. Kiểm tra Todo có tồn tại không (không load Items)
            var todoSpec = new TodoByIdSpec(todoId);
            var todoExists = await _repository.AnyAsync(todoSpec);

            if (!todoExists)
            {
                _logger.LogError($"Todo with id: {todoId} not found.");
                throw new NotFoundException($"Todo with id: {todoId} not found.");
            }

            // 2. Bulk delete tất cả completed items (1 query, không load vào RAM)
            // SQL: DELETE FROM TodoItems WHERE TodoListId = @todoId AND IsCompleted = 1
            var deletedCount = await _todoItemRepository.ExecuteDeleteAsync(
                predicate: i => i.TodoListId == todoId && i.IsCompleted
            );

            _logger.LogInformation($"Deleted {deletedCount} completed items from Todo {todoId}.");
            return deletedCount;
        }
    }
}
