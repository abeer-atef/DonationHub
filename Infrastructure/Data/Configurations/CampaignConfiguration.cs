

using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
    {
        public void Configure(EntityTypeBuilder<Campaign> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(x => x.TitleAr).IsRequired().HasMaxLength(200);
            builder.Property(x => x.TitleEn).IsRequired().HasMaxLength(200);
            builder.Property(x => x.DescriptionAr).IsRequired().HasMaxLength(1000);
            builder.Property(x => x.DescriptionEn).IsRequired().HasMaxLength(1000);
            builder.Property(x => x.BannerFileName).HasMaxLength(300);

            builder.Property(x => x.GoalAmount).HasPrecision(18, 2);
            builder.Property(x => x.RaisedAmount).HasPrecision(18, 2);

            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.Ignore(c => c.Goal);
            builder.Ignore(c => c.Raised);

            builder.HasOne<Category>()
                .WithMany()
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(c => !c.IsDeleted);

        }
    }
}