using HotelRezervacije.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelRezervacije.Infrastructure.Data.Configurations
{
    public class TipSobeConfiguration : IEntityTypeConfiguration<TipSobe>
    {
        public void Configure(EntityTypeBuilder<TipSobe> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Naziv)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(t => t.CijenaPoNoci)
                .IsRequired()
                .HasPrecision(18, 2);
        }
    }
}
