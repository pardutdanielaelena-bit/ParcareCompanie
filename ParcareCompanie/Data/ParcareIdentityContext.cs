using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ParcareCompanie.Models;

namespace ParcareCompanie.Data
{
    public class ParcareIdentityContext : IdentityDbContext<Utilizator>
    {
        public ParcareIdentityContext(DbContextOptions<ParcareIdentityContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Ignoră TipVehicul complet - e gestionat de ParcareContext
            builder.Ignore<TipVehicul>();
            builder.Ignore<LocParcare>();
            builder.Ignore<Rezervare>();
        }
    }
}
