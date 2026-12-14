using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Records;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces.Managers;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.Implementation
{
    public class AccountService<TKey> : IAccountService where TKey : notnull
    {
        IAccountManager<TKey> _accountManager;

        public AccountService(IAccountManager<TKey> accountManager)
        {
            _accountManager = accountManager;
        }

        public IList<IUser<int>> SelectAll()
        {
            return _accountManager.SelectAll();
        }

        public async Task<EditAccountViewModel> GetUserInfo(int id)
        {
            var user = await _accountManager.GetUserInfo(id);
            EditAccountViewModel userVM = new EditAccountViewModel
            {
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                City = user.City,
                ZipCode = user.ZipCode,
                Country = user.Country,
                Email = user.Email
            };
            return userVM;
        }

        public async Task<string> GetUserName(int id)
        {
            var user = await _accountManager.GetUserName(id);
            return user;
        }

        public async Task<int?> GetUserCardId(string username)
        {
            return await _accountManager.GetUserCardId(username);
        }

        public async Task<bool> AddCardToUser(string username, int cardId)
        {
            return await _accountManager.AddCardToUser(username, cardId);
        }

        public async Task<bool> DeleteCardFromUser(string username, int cardId)
        {
            return await _accountManager.DeleteCardFromUser(username, cardId);
        }

        public async Task<string[]> Registration(RegistrationViewModel vm, params Roles[] roles)
        {
            IUser<TKey> user = new UserRecord<TKey>
            {
                UserName = vm.UserName,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                Address = vm.Address,
                City = vm.City,
                ZipCode = vm.ZipCode,
                Country = vm.Country
            };

            var errors = await _accountManager.Create(user, vm.Password, roles);
            return errors;
        }

        public async Task<EditAccountViewModel> GetAccountEditInfo(string username)
        {
            var user = await _accountManager.GetAccountEditInfo(username);
            EditAccountViewModel userVM = new EditAccountViewModel
            {
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                City = user.City,
                ZipCode = user.ZipCode,
                Country = user.Country,
                Email = user.Email
            };
            return userVM;
        }

        public async Task<bool> EditAccountInfo(string username, EditAccountViewModel vm)
        {
            IUser<TKey> user = new UserRecord<TKey>
            {
                UserName = vm.UserName,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                Address = vm.Address,
                City = vm.City,
                ZipCode = vm.ZipCode,
                Country = vm.Country
            };
            return await _accountManager.EditAccount(username, user);

        }

        public Task<double?> GetUserBalance(string username)
        {
            return _accountManager.GetUserBalance(username);
        }

        public Task<bool> UpdateUserBalance(string username, double updateBalance)
        {
            return _accountManager.UpdateUserBalance(username, updateBalance);
        }

        public async Task<bool> Login(LoginViewModel vm)
        {
            return await _accountManager.Login(vm.UserName, vm.Password);
        }

        public Task Logout()
        {
            return _accountManager.Logout();
        }

        public Task<bool> DeleteAccount(string username)
        {
            return _accountManager.DeleteAccount(username);
        }
    }
}
