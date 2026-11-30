using System;
using System.Collections.Generic;
using System.Text;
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

        public async Task<string[]> Registration(RegistrationViewModel vm, params Roles[] roles)
        {
            IUser<TKey> user = new UserRecord<TKey>
            {
                Username = vm.Username,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                Address = vm.Address,
                City = vm.City,
                ZipCode = vm.ZipCode,
                Country = vm.Country,
                Balance = 0.0
            };

            var errors = await _accountManager.Create(user, vm.Password, roles);
            return errors;
        }

        public async Task<bool> Login(LoginViewModel vm)
        {
            return await _accountManager.Login(vm.Username, vm.Password);
        }

        public Task Logout()
        {
            return _accountManager.Logout();
        }
    }
}
