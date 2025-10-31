using System;
using System.Collections.Generic;
using ConsoleApp2.Models;
using ConsoleApp2.Core.Helpers;
using Newtonsoft.Json;
using System.Diagnostics;

namespace ConsoleApp2.Core.Repositories
{
    public class AccountRepository
    {
        private readonly List<Account> _accountsList;
        private readonly Dictionary<string, Account> _accountDictionary;

        public AccountRepository()
        {
            _accountDictionary = new Dictionary<string, Account>();
            _accountsList = AccountFileReader();
            Initialize();
        }

        public List<Account> AccountFileReader()
        {
            string json = JsonHelper.GetJsonString("accounts");
            return JsonConvert.DeserializeObject<List<Account>>(json) ?? new List<Account>();
        }

        public void AccountsFileSave(List<Account> accounts)
        {
            string json = JsonConvert.SerializeObject(accounts);
            JsonHelper.WriteJsonFile("accounts", json);
        }

        public Account GetAccount(string email)
        {
            if (CheckIfEmailExist(_accountDictionary, email))
            {
                if (_accountDictionary[email] != null)
                {
                    return _accountDictionary[email];
                }
            }
            return null;
        }

        public void CreateAccount(string name, int age, string email, string credit, string pass)
        {
            var NewAccount = new Account()
            {
                Id = CreateAccountId(),
                Name = name,
                Age = age,
                Emailaddress = CheckInput.ReplaceIllegalCharacters(email),
                TableId = { },
                CreditcardInfo = credit,
                Password = Hasher.ToHash(CheckInput.ReplaceIllegalCharacters(pass))
            };

            _accountsList.Add(NewAccount);
            AccountsFileSave(_accountsList);

            Console.WriteLine("The registration has been completed.\n\n");
        }

        public void UpdateAccountTable(string email, int[] tableIds)
        {
            var index = _accountsList.FindIndex(x => x.Emailaddress == email);
            if (index != -1)
            {
                var account = _accountsList[index];
                account.TableId = tableIds;

                _accountsList[index] = account;
                AccountsFileSave(_accountsList);
            }
        }

        private void Initialize()
        {
            foreach (var account in _accountsList)
            {
                _accountDictionary.Add(account.Emailaddress, account);
            }
        }

        private int CreateAccountId()
        {
            int NewID = 0;
            foreach (var account in _accountsList)
            {
                if (account.Id > NewID)
                {
                    NewID = account.Id;
                }
            }
            NewID = NewID + 1;
            return NewID;
        }

        private bool CheckIfEmailExist(Dictionary<string, Account> accountDictionary, string email)
        {
            if (accountDictionary.ContainsKey(email))
            {
                return true;
            }
            else if (email == String.Empty)
            {
                Debug.WriteLine("Email is leeg");
            }

            return false;
        }
    }
}
