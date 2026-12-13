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

        public IList<UserLocation> SelectByLocationId(int locationId)
        {
            return _userLocationRepository.GetAll(userLocation => userLocation.LocationId == locationId).ToList();
        }

        public void Create(UserLocation userLocation)
        {
            _userLocationRepository.Add(userLocation);
        }
    }
}
