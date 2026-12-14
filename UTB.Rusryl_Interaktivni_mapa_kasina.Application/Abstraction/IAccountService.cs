using UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction
{
    public interface IAccountService
    {
        IList<IUser<int>> SelectAll();
        Task<string[]> Registration(RegistrationViewModel vm, params Roles[] roles);
        Task<bool> Login(LoginViewModel vm);
        Task<EditAccountViewModel> GetUserInfo(int id);
        Task<string> GetUserName(int id);
        Task<int?> GetUserCardId(string username);
        Task<bool> AddCardToUser(string username, int cardId);
        Task<bool> DeleteCardFromUser(string username, int cardId);
        Task Logout();
        Task<bool> EditAccountInfo(string username, EditAccountViewModel vm);
        Task<double?> GetUserBalance(string username);
        Task<EditAccountViewModel> GetAccountEditInfo(string username);
        Task<bool> UpdateUserBalance(string username, double updateBalance);
        Task<bool> DeleteAccount(string username);
    }
}
