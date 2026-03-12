using Ardalis.Specification;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces
{
    //	Read-only repository — chỉ các method đọc, không có write. Dùng cho query-only cases để enforce rõ ràng intent.
    public interface IReadRepository<T> : IReadRepositoryBase<T> where T : class, IAggregateRoot
    {
    }
}
