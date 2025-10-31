using System;
using ConsoleApp2.Core.Repositories;
using ConsoleApp2.Core.Helpers;

namespace ConsoleApp2.Core.Logic
{
    public class Login
    {
        private static Login instance = null;
        private readonly AccountRepository _accountRepository;

        private string userNameLogin;
        private string userEmailaddress;

        private Login()
        {
            _accountRepository = new AccountRepository();
        }

        public static Login Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Login();
                }
                return instance;
            }
        }

        public void SetUserName(string userName)
        {
            userNameLogin = userName;
        }

        public string GetUserName()
        {
            return userNameLogin;
        }

        public void SetEmailAddress(string userEmail)
        {
            userEmailaddress = userEmail;
        }

        public string GetEmailAddress()
        {
            return userEmailaddress;
        }

        public bool CheckLogin(string emailAddress, string password)
        {
            string pass = Hasher.ToHash(password);
            var accountToCheck =  _accountRepository.GetAccount(emailAddress);
            if (accountToCheck != null && Hasher.CompairHashses(accountToCheck.Password, pass))
            {
                SetUserName(accountToCheck.Name);
                SetEmailAddress(emailAddress);

                Console.WriteLine("\nLogin voltooid!");
                Console.ReadLine();
                return true;
            }
            return false;
        }
    }
}
