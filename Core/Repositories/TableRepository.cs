using ConsoleApp2.Core.Helpers;
using ConsoleApp2.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp2.Core.Repositories
{
    public class TableRepository
    {
        private readonly List<Table> _tableList;
        private readonly Dictionary<int, Table> _tableDictionary;

        public TableRepository()
        {
            _tableDictionary = new Dictionary<int, Table>();
            _tableList = TableFileReader();
            Initialize();        
        }

        public List<Table> TableFileReader()
        {
            string json = JsonHelper.GetJsonString("tables");
            return JsonConvert.DeserializeObject<List<Table>>(json) ?? new List<Table>();
        }

        public void TableFileSave(List<Table> tables)
        {
            string json = JsonConvert.SerializeObject(tables);
            JsonHelper.WriteJsonFile("tables", json);
        }

        public void UpdateTable(string email, List<string> dishes, bool available)
        {
            var indices = _tableList
                .Select((t, i) => new { t, i })
                .Where(x => x.t.EmailAddress == email)
                .Select(x => x.i).ToList();

            foreach(var index in indices)
            {
                var table = _tableList[index];

                table.EmailAddress = email;
                table.Dishes = dishes;
                table.Open = available;

                _tableList[index] = table;
                TableFileSave(_tableList);
            }
        }
  
        private void Initialize()
        {
            foreach (var table in _tableList)
            {
                _tableDictionary.Add(table.TableId, table);
            }
        }
    }
}
