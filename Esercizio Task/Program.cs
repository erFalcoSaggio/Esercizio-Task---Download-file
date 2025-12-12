using System.Diagnostics;
using System.Threading.Tasks;

namespace Esercizio_Task
{
    internal class Program
    {
        static async Task<string> DownloadFile(string fileName, int fileDimension) {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Downloading {fileName} ({fileDimension}MB)");
            Console.ForegroundColor = ConsoleColor.White;

            Random rnd = new Random();
            int progress = 0;

            while (progress < 100)
            {
                int step = rnd.Next(1, 50);
                progress += step;

                if (progress > 100)
                    progress = 100;

                await Task.Delay(fileDimension * 20);
                Console.WriteLine($"{fileName}: {progress}%");
            }

            return $"File {fileName} downloaded!";
        }
        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello!");
            var files = new List<(string fileName, int fileDimension)>()
            {
                ("file1.txt", 20),
                ("file2.mp3", 555),
                ("file3.mp4", 834),
                ("file4.zip", 32),
                ("file5.pdf", 45)
            };

            //sequenziale
            Stopwatch sw = Stopwatch.StartNew();
            sw.Start();

            foreach (var file in files)
            {
                string result = await DownloadFile(file.fileName, file.fileDimension);
                Console.ForegroundColor = ConsoleColor.Green; 
                Console.WriteLine(result);
                Console.ForegroundColor = ConsoleColor.White;
            }

            sw.Stop();
            

            //parallelo
            Stopwatch sw2 = Stopwatch.StartNew();
            List<Task<string>> downloads = new List<Task<string>>();

            foreach (var file in files)
            {
                downloads.Add(DownloadFile(file.fileName, file.fileDimension));
            }

            

            string[] results = await Task.WhenAll(downloads);

            foreach (var r in results)
                Console.WriteLine(r);

            sw2.Stop();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Total time taken: {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"\nTempo parallelo: {sw2.ElapsedMilliseconds} ms");
            while (downloads.Count > 0)
            {
                Task<string> finishedTask = await Task.WhenAny(downloads);
                Console.WriteLine($">> Finito: {await finishedTask}");
                downloads.Remove(finishedTask);
            }
        }
    }
}
