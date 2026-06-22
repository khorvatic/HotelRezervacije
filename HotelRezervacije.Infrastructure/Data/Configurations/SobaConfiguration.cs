using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class SobaConfiguration : IEntityTypeConfiguration<Soba>
    {
        public void Configure(EntityTypeBuilder<Soba> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.BrojSobe)
                .IsRequired()
                .HasMaxLength(10);

            builder.HasOne(s => s.Hotel)
                .WithMany(h => h.Sobe)
                .HasForeignKey(s => s.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.TipSobe)
                .WithMany(t => t.Sobe)
                .HasForeignKey(s => s.TipSobeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
