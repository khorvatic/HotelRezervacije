using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class PlacanjeConfiguration : IEntityTypeConfiguration<Placanje>
    {
        public void Configure(EntityTypeBuilder<Placanje> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Iznos)
                .HasPrecision(18, 2);

            builder.HasOne(p => p.Rezervacija)
                .WithOne(r => r.Placanje)
                .HasForeignKey<Placanje>(p => p.RezervacijaId);

            builder.Property(p => p.MetodaPlacanja)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(p => p.StatusPlacanja)
                .HasConversion<string>()
                .HasMaxLength(20);
        }
    }
}
