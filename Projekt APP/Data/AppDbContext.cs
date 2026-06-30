using System.Data.Entity;
using Projekt_APP.Models;

namespace Projekt_APP.Data
{
    public class AppDbContext : DbContext
    {
        // TUTAJ ZMIANA: Prawidłowa nazwa z pliku App.config
        public AppDbContext() : base("name=AppDbContext")
        {
        }

        public DbSet<Waluta> Waluty { get; set; }
        public DbSet<Gielda> Gieldy { get; set; }
        public DbSet<TypWaloru> TypyWalorow { get; set; }
        public DbSet<Pracownik> Pracownicy { get; set; }
        public DbSet<Walor> Walory { get; set; }
        public DbSet<Portfel> Portfele { get; set; }
        public DbSet<PozycjaPortfela> PozycjePortfeli { get; set; }
        public DbSet<Notowanie> Notowania { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Konfiguracja precyzji dla cen (DECIMAL(18,4)) 
            modelBuilder.Entity<Notowanie>().Property(n => n.Cena_Otwarcia).HasPrecision(18, 4);
            modelBuilder.Entity<Notowanie>().Property(n => n.Cena_Zamkniecia).HasPrecision(18, 4);
            modelBuilder.Entity<Notowanie>().Property(n => n.Cena_Max).HasPrecision(18, 4);
            modelBuilder.Entity<Notowanie>().Property(n => n.Cena_Min).HasPrecision(18, 4);

            // Konfiguracja precyzji dla portfela (DECIMAL(18,8)) 
            modelBuilder.Entity<PozycjaPortfela>().Property(p => p.Ilosc_Jednostek).HasPrecision(18, 8);

            base.OnModelCreating(modelBuilder);
        }
    }
}