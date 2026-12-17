using HusOverblik.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HusOverblik.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Household> Households { get; set; }

        public DbSet<HouseholdMember> HouseholdMembers { get; set; }


        public DbSet<TemperatureType> TemperatureTypes { get; set; }

        public DbSet<Zoner> Zoners { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            PivotSetUp(builder);
        }

        private void PivotSetUp(ModelBuilder builder)
        {
            builder.Entity<Household>()
            .HasIndex(x => x.Uuid)
            .IsUnique();


            builder.Entity<HouseholdMember>(entity =>
            {
                entity.HasKey(dp => dp.Id);

                entity.HasOne(dp => dp.Household)
                    .WithMany(h => h.Members)
                    .HasForeignKey(dp => dp.HouseholdId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(dp => dp.ApplicationUser)
                    .WithMany(u => u.HouseholdMembers)
                    .HasForeignKey(dp => dp.ApplicationUserId)
                     .OnDelete(DeleteBehavior.Cascade);

                entity.Property(x => x.Role)
                .HasConversion<int>()
                .IsRequired();

                entity.HasIndex(dp => new
                {
                    dp.ApplicationUserId,
                    dp.HouseholdId
                }).IsUnique();

                entity.HasIndex(x => x.HouseholdId);
            });
        }
    }
}
