using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction
{
    public interface ILocationAppService
    {
        IList<Location> SelectAll();
        public Location? SelectById(int id);
        void Create(Location location);
        void Edit(Location editedLocation);
        bool Delete(int id);
    }
}
