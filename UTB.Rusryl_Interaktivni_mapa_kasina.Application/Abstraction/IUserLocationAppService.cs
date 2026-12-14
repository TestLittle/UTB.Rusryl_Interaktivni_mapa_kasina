using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction
{
    public interface IUserLocationAppService
    {
        IList<UserLocation> SelectByUserId(int userId);
        UserLocation SelectByLocationId(int locationId);
        UserLocation SelectByLocationAndUserId(int userId, int locationId);
        IList<UserLocation> SelectByCreatorId(int creatorId);
        void Create(UserLocation userLocation);
        bool IsVisited(int userId, int locationId);
        void SetVisited(int userId, int locationId, bool isVisited);
    }
}
