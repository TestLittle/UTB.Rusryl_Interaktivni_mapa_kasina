using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Database.Seeding;
using UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Identity;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Database
{
    public class CasinoMapDbContext : IdentityDbContext<User, Role, int>
    {
        public DbSet<LocationType> LocationTypes { get; set; }
        public DbSet<LocationKind> LocationKinds { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<CardType> CardTypes { get; set; }
        public DbSet<UserLocation> UserLocations { get; set; }

        public CasinoMapDbContext(DbContextOptions<CasinoMapDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            LocationTypeInit locationTypeInit = new LocationTypeInit();
            modelBuilder.Entity<LocationType>().HasData(locationTypeInit.GetLocationTypes());

            LocationKindInit locationKindInit = new LocationKindInit();
            modelBuilder.Entity<LocationKind>().HasData(locationKindInit.GetLocationKinds());
            
            LocationInit locationInit = new LocationInit();
            modelBuilder.Entity<Location>().HasData(locationInit.GetLocations());

            GameInit gameInit = new GameInit();
            modelBuilder.Entity<Game>().HasData(gameInit.GetGames());

            CardTypeInit cardTypeInit = new CardTypeInit();
            modelBuilder.Entity<CardType>().HasData(cardTypeInit.GetCardTypes());

            CardInit cardInit = new CardInit();
            modelBuilder.Entity<Card>().HasData(cardInit.GetCards());

            CommentInit commentInit = new CommentInit();
            modelBuilder.Entity<Comment>().HasData(commentInit.GetComments());

            UserLocationInit userLocationInit = new UserLocationInit();
            modelBuilder.Entity<UserLocation>().HasData(userLocationInit.GetUserLocations());

            RoleInit roleInit = new RoleInit();
            modelBuilder.Entity<Role>().HasData(roleInit.GetRolesALU());

            UserInit userInit = new UserInit();
            User admin = userInit.GetAdmin();
            modelBuilder.Entity<User>().HasData(admin);

            UserRoleInit userRoleInit = new UserRoleInit();
            List<IdentityUserRole<int>> adminUserRoles = userRoleInit.GetRolesForAdmin();
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(adminUserRoles);

            modelBuilder.Entity<Comment>().HasOne<User>(e => e.User as User);

            modelBuilder.Entity<UserLocation>().HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserLocation>().HasOne<Location>(userLocation => userLocation.Location).WithMany().HasForeignKey("LocationId").OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserLocation>().Ignore(nameof(UserLocation.User));
            modelBuilder.Entity<UserLocation>().HasIndex("UserId", "LocationId").IsUnique();

        }
    }
}
