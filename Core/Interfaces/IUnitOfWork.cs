namespace Core.Interfaces
{
    /// <summary>
    /// Unit of Work: gom các thao tác ghi dữ liệu thành một transaction.
    /// Nếu có lỗi, toàn bộ thao tác trong transaction sẽ rollback.
    /// </summary>
    public interface IUnitOfWork
    {
        /*
         SaveChangesAsync (đúng chính tả, không phải saveChangeAssync) thường mang nghĩa:
        •	chỉ “flush” thay đổi từ DbContext xuống DB.
        Còn ExecuteInTransactionAsync(...) của bạn đang:
        •	BeginTransaction
        •	chạy toàn bộ action
        •	Commit hoặc Rollback
        Nên tên hiện tại phản ánh đúng hành vi hơn.
        Nếu đặt tên SaveChangesAsync cho method wrapper transaction thì dễ gây hiểu nhầm.
        Nếu bạn muốn style EF quen thuộc, có thể thêm API riêng:
        •	SaveChangesAsync()
        •	BeginTransactionAsync()/CommitAsync()/RollbackAsync()

        DbContext là “phiên làm việc” đại diện cho một database (hoặc một nhóm schema) trong EF Core, và bên trong nó có nhiều DbSet<T> tương ứng với nhiều table.
        Ví dụ trong CatalogContext của bạn:
        •	DbSet<Todo> Todos
        •	DbSet<TodoItem> TodoItems
        •	DbSet<Category> Categories
        => 1 DbContext quản lý nhiều bảng, tracking entity, query, transaction, và SaveChanges.

        •	UnitOfWork : IDisposable thường dùng để giải phóng resource thủ công (transaction, connection, context).
        •	Nhưng trong ASP.NET Core + DI hiện đại, DbContext là scoped và container tự dispose cuối request.
        •	Vì vậy IUnitOfWork không bắt buộc phải IDisposable nếu nó chỉ bọc DbContext do DI quản lý.
        Thực tế hiện nay:
        •	Nếu bạn tự giữ resource dài hạn hoặc transaction object trong class → cân nhắc IDisposable/IAsyncDisposable.
        •	Nếu chỉ gọi ExecuteInTransactionAsync(...) như bạn đang làm → không cần expose IDisposable ở interface.

         */
        Task ExecuteInTransactionAsync(Func<Task> action); // func<task> để đảm bảo action có thể là một phương thức bất đồng bộ (async)
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action); // func<task<T>> để đảm bảo action có thể là một phương thức bất đồng bộ (async) trả về giá trị kiểu T
    }
}
 