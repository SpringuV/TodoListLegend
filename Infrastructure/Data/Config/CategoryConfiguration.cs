using Microsoft.EntityFrameworkCore;
using Core.Entities.Categories;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    public class CategoryConfiguration: IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);

            builder.HasMany(c => c.Items) // category có nhiều item (todo)
                .WithOne(t => t.Category) // mỗi todo chỉ thuộc về 1 category
                .HasForeignKey(t => t.CategoryId) // khóa ngoại trong bảng todo trỏ về category
                .OnDelete(DeleteBehavior.Cascade); // khi xóa category thì xóa luôn các todo liên quan
        }
    }
}
