using System;
using System.Text.RegularExpressions;

namespace ConsoleApp2.Core.Helpers
{
    public class CheckInput
    {
        public static string ReplaceIllegalCharacters(string inputString)
        {
            try
            {
                return Regex.Replace(inputString, @"[^\w\.@-]", "",
                                     RegexOptions.None, TimeSpan.FromSeconds(1.5));
            }
            
            catch (RegexMatchTimeoutException)
            {
                return String.Empty;
            }
        }

        public static bool CheckIntInput(string input)
        {
            if(int.TryParse(input, out int result))
            {
                return true;
            }
            return false;
        }
    }
}
