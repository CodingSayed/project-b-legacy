using System;
using System.Collections.Generic;
using System.Diagnostics;
using ConsoleApp2.Models;
using ConsoleApp2.Core.Repositories;

namespace ConsoleApp2.Core.Logic
{
    public class Reservation
    {      
        private readonly Login _login;
        private readonly TableRepository _tableRepository;
        private readonly AccountRepository _accountRepository;
        private readonly Start _start;
        private int _countInputTables;

        public Reservation(Start start)
        {
            _start = start;
            _login = Login.Instance;
            _tableRepository = new TableRepository();
            _accountRepository = new AccountRepository();
        }

        public int GetTotalTables(string input )
        {
            int totalGuests = ConvertToInt(input);
            int totalTables = GetTotaltables(totalGuests);
            return totalTables;
        }

        public bool CheckInput(string input)
        {
            int i;
            bool success = int.TryParse(input, out i);
            return success;
        }

        public int ConvertToInt(string input)
        {
            int noOfGuests = Convert.ToInt32(input);
            return noOfGuests;
        }

        public int GetTotaltables(int input)
        {
            int extraTable;
            if (input % 4 != 0)
            {
                extraTable = 1;
            }
            else
            {
                extraTable = 0;
            }

            int totalTables = (input / 4) + extraTable;
            _countInputTables = totalTables;
            return totalTables;         
        }

        public int CountAvailableTables()
        {
            var tablesList = _tableRepository.TableFileReader();
            int countAvailable = 0;

            foreach (Table table in tablesList)
            {
                if (table.Open == true)
                {
                    countAvailable++;
                }
                else
                {
                    Debug.WriteLine("This table is NOT available");
                }
            }
            return countAvailable;
        }

        public void UpdateAvailableTables()
        {
            var tableList = _tableRepository.TableFileReader();
            int count = 0;
            List<int> tableIds = new List<int>();

            for (int i = 0; i < tableList.Count; i++)
            {
                if (tableList[i].Open == true)
                {
                    count++;

                    tableList[i] = SetTableData(tableList[i], false, _login.GetEmailAddress());
                    tableIds.Add(tableList[i].TableId);                                    
                }

                if (count == _countInputTables)
                {
                    break;
                }
            }
            _accountRepository.UpdateAccountTable(_login.GetEmailAddress(), tableIds.ToArray());
            _tableRepository.TableFileSave(tableList);

            _start.UserDashboard(_login.GetUserName());
        }

        public Table SetTableData(Table tables, bool IsOpen, string email)
        {
            tables.Open = IsOpen;
            tables.EmailAddress = email;
            return tables;
        }
    }
}
