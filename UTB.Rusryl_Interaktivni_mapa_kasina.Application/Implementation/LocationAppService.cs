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

        public string? SelectLocationName(int id)
        {
            return _locationRepository.GetById(id).Name;
        }

        public void Create(Location location)
        {
            _locationRepository.Add(location);
        }

        public void Edit(Location editedLocation)
        {
            Location? location = _locationRepository.GetById(editedLocation.Id);

            if (location != null)
            {
                location.Name = editedLocation.Name;
                location.ImageSrc = editedLocation.ImageSrc;
                location.Address = editedLocation.Address;
                location.Longitude = editedLocation.Longitude;
                location.Latitude = editedLocation.Latitude;
                location.LocationTypeId = editedLocation.LocationTypeId;
                location.LocationKindId = editedLocation.LocationKindId;
                _locationRepository.Edit(location);
            }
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
