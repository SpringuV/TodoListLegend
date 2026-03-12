using Core.Entities.Categories;
using Core.Entities.TodoAggregate;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Infrastructure.Data
{
    public class CatalogContext : DbContext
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Tự động quét và áp dụng TẤT CẢ các class IEntityTypeConfiguration trong assembly này
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            //modelBuilder.Entity<Todo>()
            //    .HasMany(t => t.Items)
            //    .WithOne()
            //    .HasForeignKey(i => i.CategoryId)
            //    .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
