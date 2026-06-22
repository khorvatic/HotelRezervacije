using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class KorisnikUlogaConfiguration : IEntityTypeConfiguration<KorisnikUloga>
    {
        public void Configure(EntityTypeBuilder<KorisnikUloga> builder)
        {
            builder.HasKey(ku => new { ku.KorisnikId, ku.UlogaId });
            
            builder.HasOne(ku => ku.Korisnik)
                .WithMany(k => k.KorisnikUloge)
                .HasForeignKey(ku => ku.KorisnikId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ku => ku.Uloga)
                .WithMany(u => u.KorisnikUloge)
                .HasForeignKey(ku => ku.UlogaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
