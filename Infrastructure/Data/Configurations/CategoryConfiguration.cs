


using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {

        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.NameAr).IsRequired().HasMaxLength(100);
            builder.Property(c => c.NameEn).IsRequired().HasMaxLength(100);
            builder.Property(c => c.DescriptionAr).HasMaxLength(500).IsRequired(false);
            builder.Property(c => c.DescriptionEn).HasMaxLength(500).IsRequired(false);

            builder.HasIndex(c => c.NameAr).IsUnique();
            builder.HasIndex(c => c.NameEn).IsUnique();

        }
    }
}