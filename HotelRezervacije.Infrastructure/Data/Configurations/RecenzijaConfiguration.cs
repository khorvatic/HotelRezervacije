using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class RecenzijaConfiguration : IEntityTypeConfiguration<Recenzija>
    {
        public void Configure(EntityTypeBuilder<Recenzija> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Ocjena)
                .IsRequired();
            
            builder.HasOne(r => r.Korisnik)
                .WithMany(k => k.Recenzije)
                .HasForeignKey(r => r.KorisnikId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Hotel)
                .WithMany(h => h.Recenzije)
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
