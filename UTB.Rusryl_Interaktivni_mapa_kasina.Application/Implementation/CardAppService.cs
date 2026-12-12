using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Repositories;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Implementation
{
    public class CardAppService : ICardAppService
    {
        ICardRepository _cardRepository;
        public CardAppService(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public IList<Card> SelectAll()
        {
            return _cardRepository.GetAll().ToList();
        }

        public Card? SelectById(int id)
        {
            return _cardRepository.GetById(id);
        }

        public void Create(Card card)
        {
            _cardRepository.Add(card);
        }

        public bool Edit(Card editedCard)
        {
            bool edited = false;
            Card? card = _cardRepository.GetById(editedCard.Id);
            if(card != null)
            {
                card.CardNumber = editedCard.CardNumber;
                card.ExpirationDate = editedCard.ExpirationDate;
                card.SecurityCode = editedCard.SecurityCode;
                card.CardTypeId = editedCard.CardTypeId;
                _cardRepository.Edit(card);
                edited = true;
            }
            return edited;
        }

        public bool Delete(int id)
        {
            bool deleted = false;
            Card? card = _cardRepository.GetById(id);
            if (card != null) {
                _cardRepository.Delete(card);
                deleted = true;
            }

            return deleted;
        }
    }
}
