using Core.Interfaces;

namespace Application.UseCase.TodoUseCase
{
    public abstract class BaseUseCase<T> where T : class, IAggregateRoot
    {
        protected readonly IRepository<T> _repository;
        protected readonly IAppLogger<T> _logger;

        protected BaseUseCase(IRepository<T> repository, IAppLogger<T> logger)
        {
            _repository = repository;
            _logger = logger;
        }
    }
}
