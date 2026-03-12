using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Ardalis.Specification;

namespace Core.Interfaces
{
    // Write repository — các method: AddAsync, UpdateAsync, DeleteAsync, GetByIdAsync, FirstOrDefaultAsync, ListAsync. T ph?i là IAggregateRoot
    public interface IRepository<T> : IRepositoryBase<T> where T : class, IAggregateRoot
    {
        /// <summary>
        /// Bulk update: thực hiện UPDATE query trực tiếp trên DB mà không load entities vào RAM.
        /// EF Core 7+ ExecuteUpdateAsync.
        /// </summary>
        Task<int> ExecuteUpdateAsync<TProperty>(
            Expression<Func<T, bool>> predicate,
            Expression<Func<T, TProperty>> propertySelector,
            TProperty newValue,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Bulk delete: thực hiện DELETE query trực tiếp trên DB mà không load entities vào RAM.
        /// EF Core 7+ ExecuteDeleteAsync.
        /// </summary>
        Task<int> ExecuteDeleteAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);
    }
}
