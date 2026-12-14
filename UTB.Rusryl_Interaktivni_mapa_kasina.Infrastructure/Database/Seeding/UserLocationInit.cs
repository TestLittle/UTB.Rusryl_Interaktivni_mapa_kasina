using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Database.Seeding
{
    internal class UserLocationInit
    {
        public IList<UserLocation> GetUserLocations()
        {
            IList<UserLocation> userLocations = new List<UserLocation>();

            userLocations.Add(new UserLocation()
            {
                Id = 1,
                UserId = 1,
                LocationId = 1,
                Visited = true
            });

            userLocations.Add(new UserLocation()
            {
                Id = 2,
                UserId = 1,
                LocationId = 2,
                Visited = false
            });

            userLocations.Add(new UserLocation()
            {
                Id = 3,
                UserId = 1,
                LocationId = 3,
                Visited = true
            });

            userLocations.Add(new UserLocation()
            {
                Id = 4,
                UserId = 1,
                LocationId = 4,
                Visited = true
            });

            userLocations.Add(new UserLocation()
            {
                Id = 5,
                UserId = 1,
                LocationId = 5,
                Visited = false
            });

            return userLocations;
        }
    }
}
