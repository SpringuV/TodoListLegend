using Core.Entities.TodoAggregate;
using Core.Interfaces;
using Domain.Exceptions;
using Domain.Extensions;
using Application.Specifications;
using Core.Exceptions;
using UseCase.Specifications;

namespace Application.UseCase.TodoUseCase;
public class CreateTodoListUseCase : BaseUseCase<Todo>
{
    private readonly ICache<int> _cache;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTodoListUseCase(
        IRepository<Todo> repository,
        IAppLogger<Todo> logger,
        ICache<int> cache,
        IUnitOfWork unitOfWork) : base(repository, logger)
    {
        _cache = cache;
        _unitOfWork = unitOfWork;
    }

    public async Task<Todo> ExecuteAsync(int categoryId, string nameTodoList)
    {
        var (startUtc, endUtc, vietNamNow) = DateTime.UtcNow.GetVietNamDayRangeUtc();
        string cacheKey = $"Todo:Count:{categoryId}:Day:{vietNamNow:dd-MM-yyyy}";

        // 1. Lấy số lượng todo trong ngày từ cache, nếu chưa có thì query DB
        var cachedCount = await _cache.GetAsync(cacheKey);
        int totalCountToday;
        // check count and exist cache key, if not exist then query database and set cache
        if (cachedCount == 0 && !await _cache.ExistsAsync(cacheKey))
        {
            var todoCountSpec = new TodoWithCheckCreatePerdaySpecifications(categoryId, startUtc, endUtc);
            totalCountToday = await _repository.CountAsync(todoCountSpec);
            await _cache.SetAsync(cacheKey, totalCountToday, TimeSpan.FromDays(Constants.Constants.VALUE_COUNT_PERDAY_CREATE_TODO_DAY));
        }
        else
        {
            totalCountToday = cachedCount;
        }

        // 2. Kiểm tra giới hạn 20 todo/ngày
        if (totalCountToday >= 20)
        {
            _logger.LogWarning($"Todo with CategoryId: {categoryId} has reached the daily limit of 20 todos. Cannot create more todos for today.");
            throw new ExceedException(
                $"You have reached the daily limit of 20 todos for CategoryId: {categoryId}. Cannot create more todos for today.");
        }

        // 3. Kiểm tra trùng tên trong toàn bộ category
        var todoSpec = new TodoWithCheckExisting(categoryId, nameTodoList);
        var todoEntity = await _repository.FirstOrDefaultAsync(todoSpec);
        if (todoEntity != null)
        {
            _logger.LogWarning($"Todo with CategoryId: {categoryId} and Name: {nameTodoList} already exists.");
            throw new ExistingException(
                $"TodoName already exist with Name: {nameTodoList}, please choose another Name");
        }

        // 4. Tạo mới (transaction)
        todoEntity = await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var newTodo = new Todo(categoryId, nameTodoList);
            await _repository.AddAsync(newTodo);
            return newTodo;
        });

        // 5. Cập nhật lại cache (tăng lên 1)
        await _cache.SetAsync(cacheKey, totalCountToday + 1, TimeSpan.FromDays(Constants.Constants.VALUE_COUNT_PERDAY_CREATE_TODO_DAY));

        return todoEntity;
    }
}
