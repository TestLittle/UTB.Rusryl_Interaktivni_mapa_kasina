using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Repositories;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Implementation
{
    public class CardTypeAppService : ICardTypeAppService
    {
        ICardTypeRepository _cardTypeRepository;
        public CardTypeAppService(ICardTypeRepository cardTypeRepository)
        {
            _cardTypeRepository = cardTypeRepository;
        }

        public string? SelectCardTypeName(int id)
        {
            return _cardTypeRepository.GetById(id).CardTypeName;
        }
    }
}
