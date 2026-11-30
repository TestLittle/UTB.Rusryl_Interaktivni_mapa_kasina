using UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Identity;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Database.Seeding
{
    internal class UserInit
    {
        public User GetAdmin()
        {
            User admin = new User()
            {
                Id = 1,
                FirstName = "Admin",
                LastName = "Stranek",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@admin.cz",
                NormalizedEmail = "ADMIN@ADMIN.CZ",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEJeP2JLFGJpMSDdPgKSzfrVW4r3k3D2NPPQgC4WAVdzK0GHV6/deiCpzHS2hul7aHQ==",
                SecurityStamp = "SEJEPXC646ZBNCDYSM3H5FRK5RWP2TN6",
                ConcurrencyStamp = "b09a83ae-cfd3-4ee7-97e6-fbcf0b0fe78c",
                PhoneNumber = null,
                PhoneNumberConfirmed = false,
                TwoFactorEnabled = false,
                LockoutEnd = null,
                LockoutEnabled = true,
                AccessFailedCount = 0,
                Address = "Havlickova 12",
                City = "Krnov",
                ZipCode = "79401",
                Country = "Czech Republic",
                Balance = 1000000.0
            };

            return admin;
        }
    }
}
