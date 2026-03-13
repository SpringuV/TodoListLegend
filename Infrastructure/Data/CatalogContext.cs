using Core.Entities.Categories;
using Core.Entities.TodoAggregate;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Infrastructure.Data
{
    public class CatalogContext : DbContext // catalog context là lớp đại diện cho database,
                                            // chứa các DbSet<T> tương ứng với các bảng trong database.
    {
        public CatalogContext(DbContextOptions<CatalogContext> options) : base(options)
        {
        }

        // table in database
        // DbSet<T> → EF Core map class C# sang bảng SQL.
        // ApplyConfigurationsFromAssembly → quét tất cả file trong thư mục Data/Config/ để tìm class nào implement
        // IEntityTypeConfiguration<T> và áp dụng chúng. Không cần khai báo từng cái một.
        public DbSet<Todo> Todos => Set<Todo>();
        public DbSet<TodoItem> TodoItems => Set<TodoItem>();
        public DbSet<Category> Categories => Set<Category>();

        // hàm này được gọi khi EF Core xây dựng mô hình dữ liệu (model) từ các class C#.
        // Chúng ta sẽ cấu hình các mối quan hệ, ràng buộc, kiểu dữ liệu,... ở đây.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Tự động quét và áp dụng TẤT CẢ các class IEntityTypeConfiguration trong assembly này
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); // assembly này là assembly chứa CatalogContext,
                                                                                           // tức là sẽ quét tất cả class trong thư mục Data/Config/
                                                                                           // sử dụng reflection để tìm class nào implement IEntityTypeConfiguration<T> và áp dụng chúng.
                                                                                           //modelBuilder.Entity<Todo>()
                                                                                           //    .HasMany(t => t.Items)
                                                                                           //    .WithOne()
                                                                                           //    .HasForeignKey(i => i.CategoryId)
                                                                                           //    .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
