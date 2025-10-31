using System.IO;

namespace ConsoleApp2.Core.Helpers
{
    public static class JsonHelper
    {
        public static string GetJsonString(string fileName)
        {
            return File.ReadAllText($"../../../Json/{fileName}.json");
        }

        public static void WriteJsonFile(string fileName, string json)
        {
            File.WriteAllText($"../../../Json/{fileName}.json", json);
        }
    }
}
