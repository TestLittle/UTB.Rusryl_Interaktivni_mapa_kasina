using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Repositories;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Implementation
{
    public class LocationAppService : ILocationAppService
    {
        ILocationRepository _locationRepository;

        public LocationAppService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public IList<Location> SelectAll()
        {
            return _locationRepository.GetAll().ToList();
        }

        public Location? SelectById(int id)
        {
            return _locationRepository.GetById(id);
        }

        public void Create(Location location)
        {
            _locationRepository.Add(location);
        }

        public void Edit(Location location)
        {
            Location? existingLocation = _locationRepository.GetById(location.Id);
            if (existingLocation == null)
            {
                return;
            }

            existingLocation.Name = location.Name;
            existingLocation.Address = location.Address;
            existingLocation.ImageSrc = location.ImageSrc;
            existingLocation.Longitude = location.Longitude;
            existingLocation.Latitude = location.Latitude;
            existingLocation.LocationTypeId = location.LocationTypeId;
            existingLocation.LocationKindId = location.LocationKindId;
            _locationRepository.Edit(existingLocation);
        }

        public bool Delete(int id)
        {
            bool deleted = false;
            Location? location = _locationRepository.GetById(id);
            if (location != null) {
                _locationRepository.Delete(location);
                deleted = true;
            }

            return deleted;
        }
    }
}
