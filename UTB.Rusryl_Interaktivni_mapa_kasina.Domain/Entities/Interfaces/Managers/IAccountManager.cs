using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces.Managers
{
    public interface IAccountManager<TKey> where TKey : notnull
    {
        Task<string[]> Create(IUser<TKey> user, string password, params Roles[] roles);
        Task<bool> Login(string username, string password);
        Task Logout();
        Task<bool> EditAccount(IUser<TKey> user, string password);
        Task<double?> GetUserBalance(string username);
        Task<bool> UpdateUserBalance(string username, double updateBalance);
        Task<bool> DeleteAccount(string username);
    }
}
