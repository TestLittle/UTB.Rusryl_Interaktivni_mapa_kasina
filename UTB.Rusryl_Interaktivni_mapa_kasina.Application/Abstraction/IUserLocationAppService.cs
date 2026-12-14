using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction
{
    public interface IUserLocationAppService
    {
        IList<UserLocation> SelectByUserId(int userId);
        UserLocation SelectByLocationId(int locationId);
        void Create(UserLocation userLocation);
        bool IsVisited(int locationId);
        void SetVisited(int locationId, bool isVisited);
    }
}
