using UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction
{
    public interface IAccountService
    {
        Task<string[]> Registration(RegistrationViewModel vm, params Roles[] roles);
        Task<bool> Login(LoginViewModel vm);
        Task Logout();
        Task<bool> EditAccountInfo(string username, EditAccountViewModel vm);
        Task<double?> GetUserBalance(string username);
        Task<EditAccountViewModel> GetAccountEditInfo(string username);
        Task<bool> UpdateUserBalance(string username, double updateBalance);
        Task<bool> DeleteAccount(string username);
    }
}
