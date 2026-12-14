using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Repositories;
using UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Database;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Repository
{
    public class CardTypeRepository : Repository<CardType, int>, ICardTypeRepository
    {
        public CardTypeRepository(CasinoMapDbContext context) : base(context)
        {

        }
    }
}
