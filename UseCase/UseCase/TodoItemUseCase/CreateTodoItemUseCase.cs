using Application.Specifications.TodoItemSpecifications;
using Application.Specifications.TodoSpecificaitons;
using Application.UseCase.TodoUseCase;
using Core.Entities.TodoAggregate;
using Core.Exceptions;
using Core.Interfaces;

namespace Application.UseCase.TodoItemUseCase
{
    /// <summary>
    /// TodoItem là Aggregate Root riêng để tránh load 100k items.
    /// Validate bằng query DB, không load toàn bộ collection.
    /// </summary>
    public class CreateTodoItemUseCase : BaseUseCase<TodoItem>
    {
        private readonly IRepository<Todo> _todoRepository;
        private readonly ICache<int?> _cacheVersion; // int? → null = chưa có version
        private readonly IUnitOfWork _unitOfWork;
        public CreateTodoItemUseCase(
            IRepository<TodoItem> repository, 
            IAppLogger<TodoItem> logger,
            IRepository<Todo> todoRepository,
            ICache<int?> cacheVersion,
            IUnitOfWork unitOfWork) 
            : base(repository, logger)
        {   
            _cacheVersion = cacheVersion;
            _todoRepository = todoRepository;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Tạo TodoItem mới với validation tối ưu (không load 100k items)
        /// </summary>
        public async Task<TodoItem> ExecuteAsync(int todoId, string title, string description, bool isCompleted = false)
        {
            // 1. Kiểm tra Todo có tồn tại không (chỉ query, không load Items)
            var todoSpec = new TodoByIdSpec(todoId);
            var todoExists = await _todoRepository.AnyAsync(todoSpec);
            
            if (!todoExists)
            {
                _logger.LogWarning($"Todo with Id {todoId} not found.");
                throw new KeyNotFoundException($"Todo with Id {todoId} not found.");
            }

            // 2. Kiểm tra trùng title (chỉ query, không load all items)
            var duplicateSpec = new TodoItemByTodoIdAndTitleSpec(todoId, title);
            var isDuplicate = await _repository.AnyAsync(duplicateSpec);
            
            if (isDuplicate)
            {
                _logger.LogWarning($"TodoItem with title '{title}' already exists in Todo {todoId}.");
                throw new DuplicateException($"TodoItem with title '{title}' already exists.");
            }

            // 3. Tạo mới và save (không load 100k items vào RAM)
            var todoItem = await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var newTodoItem = new TodoItem(todoId, title, description, isCompleted);
                await _repository.AddAsync(newTodoItem);
                return newTodoItem;
            });

            // thêm version key vào
            var versionKey = ListTodoItemUseCase.GetVersionTodoListKey(todoId);
            await _cacheVersion.SetAsync(versionKey, (await _cacheVersion.GetAsync(versionKey) ?? 0) + 1);
            _logger.LogInformation($"Created TodoItem '{title}' in Todo {todoId}.");
            return todoItem;
        }
    }
}
