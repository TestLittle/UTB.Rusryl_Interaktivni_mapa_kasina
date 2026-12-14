using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Repositories;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Implementation
{
    public class LocationTypeAppService : ILocationTypeAppService
    {
        ILocationTypeRepository _locationTypeAppRepository;

        public LocationTypeAppService(ILocationTypeRepository locationTypeAppRepository)
        {
            _locationTypeAppRepository = locationTypeAppRepository;
        }

        public string? SelectLocationTypeName(int id)
        {
            return _locationTypeAppRepository.GetById(id).LocationTypeName;
        }
    }
}
