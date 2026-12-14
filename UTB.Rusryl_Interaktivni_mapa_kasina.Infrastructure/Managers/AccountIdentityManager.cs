using System.Numerics;
using Microsoft.AspNetCore.Identity;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces.Managers;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;
using UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Identity;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Managers
{
    public class AccountIdentityManager : IAccountManager<int>
    {

        UserManager<User> userManager;
        SignInManager<User> signInManager;
        public AccountIdentityManager(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        public IList<IUser<int>> SelectAll()
        {
            List<User> users = userManager.Users.ToList();
            return users.Cast<IUser<int>>().ToList();
        }

        public async Task<IUser<int>?> GetUserInfo(int id)
        {
            return await userManager.FindByIdAsync(id.ToString());
        }

        public async Task<string> GetUserName(int id)
        {
            User? user = await userManager.FindByIdAsync(id.ToString());
            return user.UserName;
        }

        public async Task<int?> GetUserCardId(string username)
        {
            User? user = await userManager.FindByNameAsync(username);
            return user.CardId;
        }

        public async Task<bool> AddCardToUser(string username, int cardId)
        {
            User? user = await userManager.FindByNameAsync(username);
            user.CardId = cardId;
            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeleteCardFromUser(string username, int cardId)
        {
            User? user = await userManager.FindByNameAsync(username);
            user.CardId = null;
            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<string[]> Create(IUser<int> userIn, string password, params Roles[] roles)
        {
            User user = new User()
            {
                UserName = userIn.UserName,
                FirstName = userIn.FirstName,
                LastName = userIn.LastName,
                Email = userIn.Email,
                Address = userIn.Address,
                City = userIn.City,
                ZipCode = userIn.ZipCode,
                Country = userIn.Country,
                Balance = 0.0
            };
            string[] errors = null;

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                foreach(var role in roles)
                {
                    var resultRole = await userManager.AddToRoleAsync(user, role.ToString());
                    if(resultRole.Succeeded == false)
                    {
                        for(int i = 0; i < result.Errors.Count(); i++)
                        {
                            result.Errors.Append(result.Errors.ElementAt(i));
                        }
                    }
                }
            }

            if(result.Errors != null && result.Errors.Count() > 0)
            {
                errors = new string[result.Errors.Count()];
                for(int i = 0; i < result.Errors.Count(); i++)
                {
                    errors[i] = result.Errors.ElementAt(i).Description;
                }
            }
            return errors;
        }

        public async Task<IUser<int>?> GetAccountEditInfo(string username)
        {
            return await userManager.FindByNameAsync(username);
        }

        public async Task<bool> EditAccount(string username, IUser<int> userIn)
        {
            User? user = await userManager.FindByNameAsync(username);
            user.UserName = userIn.UserName;
            user.FirstName = userIn.FirstName;
            user.LastName = userIn.LastName;
            user.Email = userIn.Email;
            user.Address = userIn.Address;
            user.City = userIn.City;
            user.ZipCode = userIn.ZipCode;
            user.Country = userIn.Country;
            var result = await userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                await signInManager.RefreshSignInAsync(user);
            }
            return result.Succeeded;
        }

        public async Task<bool> Login(string username, string password)
        {
            var result = await signInManager.PasswordSignInAsync(username, password, true, true);
            return result.Succeeded;
        }

        public Task Logout()
        {
            return signInManager.SignOutAsync();
        }

        public async Task<double?> GetUserBalance(string username)
        {
            User? user = await userManager.FindByNameAsync(username);
            if(user == null)
            {
                return 0.0;
            }
            double? balance = user.Balance;
            return balance;
        }

        public async Task<bool> UpdateUserBalance(string username, double updateBalance)
        {
            User? user = await userManager.FindByNameAsync(username);
            if (user == null) {
                return false;
            }
            user.Balance += updateBalance;
            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeleteAccount(string username)
        {
            User? user = await userManager.FindByNameAsync(username);
            if (user == null)
            {
                return false;
            }

            var result = await userManager.DeleteAsync(user);
            return result.Succeeded;
        }
    }
}
