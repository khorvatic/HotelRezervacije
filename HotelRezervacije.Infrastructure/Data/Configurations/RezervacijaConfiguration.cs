using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class RezervacijaConfiguration : IEntityTypeConfiguration<Rezervacija>
    {
        public void Configure(EntityTypeBuilder<Rezervacija> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.DatumOd)
                .IsRequired();

            builder.Property(r => r.DatumDo)
                .IsRequired();

            builder.Property(r => r.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasOne(r => r.Korisnik)
                .WithMany(k => k.Rezervacije)
                .HasForeignKey(r => r.KorisnikId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Soba)
                .WithMany(s => s.Rezervacije)
                .HasForeignKey(r => r.SobaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
