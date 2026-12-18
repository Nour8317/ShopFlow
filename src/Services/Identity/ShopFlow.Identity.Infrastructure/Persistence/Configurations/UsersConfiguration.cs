using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFlow.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopFlow.Identity.Infrastructure.Persistence.Configurations
{
    public class UsersConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Email)
                .HasMaxLength(256)
                .IsRequired();

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.Property(u => u.NormalizedEmail)
                .HasMaxLength(256)
                .IsRequired();

            builder.HasIndex(u => u.NormalizedEmail)
                .IsUnique();

            builder.Property(u => u.PasswordHash)
                .IsRequired();

            builder.Property(u => u.SecurityStamp)
                .IsRequired();

            builder.Property(u => u.EmailConfirmed)
                .HasDefaultValue(false);

            builder.Property(u => u.LockoutEnabled)
                .HasDefaultValue(true);

            builder.Property(u => u.AccessFailedCount)
                .HasDefaultValue(0);

            builder.Property(u => u.CreatedAtUtc)
                .IsRequired();
        }
    }
}
