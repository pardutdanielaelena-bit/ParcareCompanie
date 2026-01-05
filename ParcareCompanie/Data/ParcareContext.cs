using Microsoft.AspNetCore.Identity.EntityFrameworkCore; 
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Models;

namespace ParcareCompanie.Data
{

    public class ParcareContext : IdentityDbContext<Utilizator>
    {
        public ParcareContext(DbContextOptions<ParcareContext> options)
            : base(options)
        {
        }

        public DbSet<TipVehicul> TipVehicul { get; set; } = default!;
        public DbSet<LocParcare> LocParcare { get; set; } = default!;
        public DbSet<Rezervare> Rezervare { get; set; } = default!;

 
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); 
        }
    }
}