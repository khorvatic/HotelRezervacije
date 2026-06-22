using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class RezervacijaUslugaConfiguration : IEntityTypeConfiguration<RezervacijaUsluga>
    {
        public void Configure(EntityTypeBuilder<RezervacijaUsluga> builder)
        {
            builder.HasKey(ru => new { ru.RezervacijaId, ru.UslugaId });
            
            builder.HasOne(ru => ru.Rezervacija)
                .WithMany(r => r.RezervacijaUsluge)
                .HasForeignKey(ru => ru.RezervacijaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ru => ru.Usluga)
                .WithMany(u => u.RezervacijaUsluge)
                .HasForeignKey(ru => ru.UslugaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
