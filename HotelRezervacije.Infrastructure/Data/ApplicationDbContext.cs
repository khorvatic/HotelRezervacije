using Microsoft.EntityFrameworkCore;
using HotelRezervacije.Domain.Models;

namespace HotelRezervacije.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Korisnik> Korisnici { get; set; }
        public DbSet<Uloga> Uloge { get; set; }
        public DbSet<KorisnikUloga> KorisnikUloge { get; set; }
        public DbSet<Hotel> Hoteli { get; set; }
        public DbSet<TipSobe> TipoviSoba { get; set; }
        public DbSet<Soba> Sobe { get; set; }
        public DbSet<Rezervacija> Rezervacije { get; set; }
        public DbSet<Usluga> Usluge { get; set; }
        public DbSet<RezervacijaUsluga> RezervacijaUsluge { get; set; }
        public DbSet<Recenzija> Recenzije { get; set; }
        public DbSet<Placanje> Placanja { get; set; }
        public object TipSobe { get; internal set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        { 
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
