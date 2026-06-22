using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using HotelRezervacije.Domain.Models;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class UlogaConfiguration : IEntityTypeConfiguration<Uloga>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Uloga> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Naziv)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
