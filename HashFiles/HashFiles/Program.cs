using System.Security.Cryptography;
using System.Text;

namespace HashFiles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string mainPath = @"C:\work\file";
            var count = 0;
            long fileSize = 0;
            List<string> list = new List<string>();
            Dictionary<string, List<string>> hashs = new Dictionary<string, List<string>>();
            using (SHA256 sha256 = SHA256.Create())
            {
                string[] files = Directory.GetFiles(mainPath);

                foreach (string filePath in files)
                {
                    string fileName = Path.GetFileName(filePath);
                    using (FileStream stream = File.OpenRead(filePath))
                    {
                        byte[] hashBytes = sha256.ComputeHash(stream);
                        StringBuilder sb = new StringBuilder();
                        foreach (byte b in hashBytes)
                        {
                            sb.Append(b.ToString("x2"));
                        }
                        var hash = sb.ToString();
                        Console.WriteLine(hash);
                        if (hashs.ContainsKey(hash))
                        {
                            list.Add(filePath);
                            hashs[hash].Add(filePath);
                            count++;
                        }
                    }
                    if (list.Count > 0)
                    {
                        foreach (string a in list)
                        {
                            FileInfo fileInfo = new FileInfo(a);
                            if (fileInfo.Exists)
                            {
                                fileSize += fileInfo.Length;
                            }
                            File.Delete(a);
                        }
                    }
                } 
            }
            Console.WriteLine($"Дублированных файлов - {count} ");
            Console.WriteLine($"Размер в килобайтах - {fileSize/1024} ");
        }
    }
}
