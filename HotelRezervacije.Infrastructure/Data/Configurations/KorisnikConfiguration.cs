using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class KorisnikConfiguration : IEntityTypeConfiguration<Korisnik>
    {
        public void Configure(EntityTypeBuilder<Korisnik> builder)
        {
            builder.HasKey(k => k.Id);

            builder.Property(k => k.Ime)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(k => k.Prezime)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(k => k.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(k => k.LozinkaHash)
                .IsRequired()
                .HasMaxLength(256);
        }
    }
}
