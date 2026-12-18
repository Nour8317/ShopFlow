using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFlow.Identity.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopFlow.Identity.Infrastructure.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("roles");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(256);

            builder.HasIndex(r => r.Name)
                .IsUnique();

            builder.Property(r => r.NormalizedName)
                .IsRequired()
                .HasMaxLength(256);

            builder.HasIndex(r => r.NormalizedName)
                .IsUnique();
        }
    }
}
