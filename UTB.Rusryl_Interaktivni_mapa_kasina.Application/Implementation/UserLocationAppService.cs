using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Repositories;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Implementation
{
    public class UserLocationAppService : IUserLocationAppService
    {
        IUserLocationRepository _userLocationRepository;

        public UserLocationAppService(IUserLocationRepository userLocationRepository)
        {
            _userLocationRepository = userLocationRepository;
        }

        public IList<UserLocation> SelectByUserId(int userId)
        {
            return _userLocationRepository.GetAll(userLocation => userLocation.UserId == userId).ToList();
        }

        public UserLocation SelectByLocationId(int locationId)
        {
            IList<UserLocation> userLocations = _userLocationRepository.GetAll(userLocation => userLocation.LocationId == locationId).ToList();
            return userLocations[0];
        }

        public void Create(UserLocation userLocation)
        {
            _userLocationRepository.Add(userLocation);
        }

        public bool IsVisited(int locationId)
        {
            UserLocation userLocation = SelectByLocationId(locationId);
            return userLocation.Visited;
        }

        public void SetVisited(int locationId, bool isVisited)
        {
            UserLocation userLocation = SelectByLocationId(locationId);
            userLocation.Visited = isVisited;
            _userLocationRepository.Edit(userLocation);
        }
    }
}
