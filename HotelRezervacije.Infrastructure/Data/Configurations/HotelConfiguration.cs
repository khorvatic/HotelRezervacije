using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.HasKey(h => h.Id);

            builder.Property(h => h.Naziv)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(h => h.Adresa)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(h => h.Grad)
                .IsRequired()
                .HasMaxLength(50);
        }
    }
}
