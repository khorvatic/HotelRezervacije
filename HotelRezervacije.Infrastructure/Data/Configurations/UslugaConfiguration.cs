using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class UslugaConfiguration : IEntityTypeConfiguration<Usluga>
    {
        public void Configure(EntityTypeBuilder<Usluga> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Naziv)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Cijena)
                .IsRequired()
                .HasPrecision(18, 2);
        }
    }
}
