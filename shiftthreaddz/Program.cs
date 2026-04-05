using System.Diagnostics;
using System.Text;

class Program
{
    static async Task EncryptAsync(string path, int ceaserindex)
    {
        Stopwatch sp = new Stopwatch();
        sp.Start();
        string text = File.ReadAllText(path);
        StringBuilder text2 = new StringBuilder();
        foreach (char x in text)
        {
            if (char.IsLetter(x))
            {
                char offset = char.IsUpper(x) ? 'A' : 'a';
                char encrypted = (char)((((x - offset) + ceaserindex) % 26) + offset);
                text2.Append(encrypted);
            }
            else
            {
                text2.Append(x);
            }
        }
        await File.WriteAllTextAsync(path + "Encrypted", text2.ToString());
        sp.Stop();
        Console.WriteLine("Finished encrypting: " + path + " time taken: " + sp);
    }
    static void Main(string[] args)
    {
        Console.WriteLine("Write the path of the folder with txt files: ");
        string path = Console.ReadLine();
        string[] txtpaths = Directory.GetFiles(path, "*.txt", SearchOption.AllDirectories);
        Stopwatch sp = new Stopwatch();
        sp.Start();
        foreach (string txt in txtpaths)
        {
            Console.WriteLine("started ecnrypting: " + txt);
            ThreadPool.QueueUserWorkItem(async x =>
            {
                await EncryptAsync(txt, 3);
            });
        }
        sp.Stop();
        Console.WriteLine("Files encrypted: " + txtpaths.Count() + " total time taken(s): " + sp.Elapsed.TotalSeconds + " on average time taken per file(s): "+ sp.Elapsed.TotalSeconds / txtpaths.Count());
        Console.WriteLine("Input soemthing to close: ");
        Console.ReadLine();
    }
}