using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PaymentAttemptConfiguration : IEntityTypeConfiguration<PaymentAttempt>
{
    public void Configure(EntityTypeBuilder<PaymentAttempt> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.StripeCheckoutSessionId).IsRequired().HasMaxLength(255);
        builder.Property(x => x.StripePaymentIntentId).HasMaxLength(255);
        builder.Property(x => x.FailureCode).HasMaxLength(100);
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne<Donation>()
         .WithMany()
         .HasForeignKey(x => x.DonationId)
         .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.StripeCheckoutSessionId).IsUnique();
    }
}