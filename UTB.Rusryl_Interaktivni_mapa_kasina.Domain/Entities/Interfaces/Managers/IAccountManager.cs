using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces.Managers
{
    public interface IAccountManager<TKey> where TKey : notnull
    {
        IList<IUser<int>> SelectAll();
        Task<IUser<TKey>?> GetUserInfo(int id);
        Task<int?> GetUserCardId(string username);
        Task<string> GetUserName(int id);
        Task<bool> AddCardToUser(string username, int cardId);
        Task<bool> DeleteCardFromUser(string username, int cardId);
        Task<string[]> Create(IUser<TKey> user, string password, params Roles[] roles);
        Task<bool> Login(string username, string password);
        Task Logout();
        Task<bool> EditAccount(string username, IUser<TKey> user);
        Task<double?> GetUserBalance(string username);
        Task<IUser<TKey>?> GetAccountEditInfo(string username);
        Task<bool> UpdateUserBalance(string username, double updateBalance);
        Task<bool> DeleteAccount(string username);
    }
}
