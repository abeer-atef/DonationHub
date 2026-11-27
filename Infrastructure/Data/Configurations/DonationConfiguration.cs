using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DonationConfiguration : IEntityTypeConfiguration<Donation>
{

    public void Configure(EntityTypeBuilder<Donation> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(x => x.FailureReason).HasMaxLength(500);
        builder.Property(x => x.ReceiptNumber).HasMaxLength(50);
        builder.Property(x => x.ReceiptFileName).HasMaxLength(260);

        builder.HasOne<ApplicationUser>()
         .WithMany()
         .HasForeignKey(x => x.DonorUserId)
         .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Campaign>()
            .WithMany()
            .HasForeignKey(d => d.CampaignId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ReceiptNumber).IsUnique();
    }
}