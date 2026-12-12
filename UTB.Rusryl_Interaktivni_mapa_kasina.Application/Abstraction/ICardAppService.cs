using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction
{
    public interface ICardAppService
    {
        IList<Card> SelectAll();
        public Card? SelectById(int id);
        void Create(Card card);
        bool Edit(Card editedCard);
        bool Delete(int id);
    }
}
