using System.Text;
using System.Security.Cryptography;


namespace ConsoleApp2.Core.Helpers
{
    public static class Hasher
    {
        private static byte[] tempSource;
        private static byte[] tempHash;

        public static string ToHash(string sSourceData)
        {
            tempSource = ASCIIEncoding.ASCII.GetBytes(sSourceData);
            tempHash = MD5.HashData(tempSource);
            return ByteArrayToString(tempHash);
        }

        private static string ByteArrayToString(byte[] arrInput)
        {
            int i;
            StringBuilder sOutput = new StringBuilder(arrInput.Length);
            for (i = 0; i < arrInput.Length; i++)
            {
                sOutput.Append(arrInput[i].ToString("X2"));
            }
            return sOutput.ToString();
        }
        public static bool CompairHashses(string tempHash2, string tempHash1)
        {
            bool bEqual = false;
            if (tempHash2.Length == tempHash1.Length)
            {
                int i = 0;
                while ((i < tempHash2.Length) && (tempHash2[i] == tempHash1[i]))
                {
                    i += 1;
                }
                if (i == tempHash2.Length)
                {
                    bEqual = true;
                }
            }
            return bEqual;
        }
    }
}
