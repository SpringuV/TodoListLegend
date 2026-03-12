using Core.Entities.TodoAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    /* file này sẽ là nơi cấu hình các mối quan hệ giữa các entity trong database, cụ thể là entity Todo.
    •	Định nghĩa khóa chính(HasKey)
    •	Định nghĩa quan hệ một - nhiều, nhiều-nhiều(HasMany, WithOne, WithMany, HasForeignKey)
    •	Cấu hình cascade delete
    •	Cấu hình property(kiểu dữ liệu, độ dài, bắt buộc, v.v.)
    •	Cấu hình index, default value, v.v.
    */
    public class TodoConfiguration: IEntityTypeConfiguration<Todo>
    {
        public void Configure(EntityTypeBuilder<Todo> builder)
        {
            // haskey → chỉ định khóa chính cho bảng. Ở đây, Id là khóa chính của bảng Todo.
            builder.HasKey(todo => todo.Id);

            //builder.Property(todo => todo.Id)
            //    .UseHiLo("todo_hilo").IsRequired();

            // logic này sẽ thiết lập mối quan hệ một-nhiều giữa Todo và TodoItem.
            // Một odo có thể có nhiều TodoItem, nhưng mỗi TodoItem chỉ thuộc về một Todo.
            // Khi một Todo bị xóa, tất cả các TodoItem liên quan cũng sẽ bị xóa theo (cascade delete).
            builder.HasMany(t => t.Items) // hasMany → chỉ định rằng một Todo có nhiều TodoItem.
                .WithOne(i => i.Todo) // withOne → chỉ định rằng mỗi TodoItem chỉ thuộc về một Todo.
                           // Nếu có một navigation property trong TodoItem trỏ về Todo,
                           // bạn có thể truyền tên của nó vào đây.
                .HasForeignKey(i => i.TodoListId) // hasForeignKey → chỉ định rằng TodoItem có một khóa ngoại (foreign key)
                                                  // trỏ về Todo thông qua thuộc tính TodoListId.
                .OnDelete(DeleteBehavior.Cascade);
            
        }
    }
}
