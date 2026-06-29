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

            builder.HasData(
                new Uloga { Id = 1, Naziv = "Admin" },
                new Uloga { Id = 2, Naziv = "Korisnik" }
            );
        }
    }
}
