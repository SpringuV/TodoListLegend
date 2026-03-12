using System.Linq.Expressions;
using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class EfRepository<T> : RepositoryBase<T>, IReadRepository<T>, IRepository<T> where T : class, IAggregateRoot
    {
        private readonly CatalogContext _dbContext;

        public EfRepository(CatalogContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Bulk update: UPDATE query trực tiếp trên DB (EF Core 7+ ExecuteUpdateAsync)
        /// </summary>
        public async Task<int> ExecuteUpdateAsync<TProperty>(
            Expression<Func<T, bool>> predicate, // điều kiện để xác định các bản ghi cần cập nhật
            Expression<Func<T, TProperty>> propertySelector, // chọn thuộc tính cần cập nhật
            TProperty newValue, // giá trị mới
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<T>() // truy cập DbSet<T> để thực hiện truy vấn
                .Where(predicate) // lọc các bản ghi thỏa mãn điều kiện
                .ExecuteUpdateAsync( // thực hiện cập nhật trực tiếp trên DB
                    setters => setters.SetProperty(propertySelector, newValue), // chỉ định thuộc tính cần cập nhật và giá trị mới
                    cancellationToken); // hỗ trợ hủy bỏ thao tác nếu cần
        }

        /// <summary>
        /// Bulk delete: DELETE query trực tiếp trên DB (EF Core 7+ ExecuteDeleteAsync)
        /// </summary>
        public async Task<int> ExecuteDeleteAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<T>()
                .Where(predicate)
                .ExecuteDeleteAsync(cancellationToken);
        }
    }
}
