namespace Aida64Util
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args is ["--verify", string key])
            {
                Console.WriteLine("Valid: {0}", ProductKey.VerifyKey(key));
                return;
            }
            else if (args is ["--convert", string keyOrFile])
            {
                if (File.Exists(keyOrFile))
                {
                    Console.WriteLine("Key: {0}", ProductKey.GetProductKeyFromFile(keyOrFile));
                    return;
                }

                Console.WriteLine(ProductKey.GetProductKeyFromFileFormat(keyOrFile));
                return;
            }
            else if (args is ["--generate"])
            {
                Console.WriteLine("Key: {0}", ProductKey.GenerateKey());
            }
            else
            {
                Console.WriteLine("Usage:");
                Console.WriteLine("\t--verify <key>");
                Console.WriteLine("\t--convert <key | file>");
                Console.WriteLine("\t--generate");
            }
        }
    }
}
