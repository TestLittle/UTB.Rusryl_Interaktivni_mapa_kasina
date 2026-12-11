using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction
{
    public interface ICommentAppService
    {
        IList<Comment> SelectAll();
        IList<Comment> SelectAllByUser(int userId);
        void Create(Comment comment);
        bool Delete(int id);
    }
}
