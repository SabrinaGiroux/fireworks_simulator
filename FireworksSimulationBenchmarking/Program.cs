using Fireworks;
using System.Diagnostics;
using ShapeLibrary;

namespace FireworksSimulationBenchmarking
{
    public class Benchmarking
    {
        static void Main(string[] args)
        {
            Stopwatch stopwatch = new Stopwatch();
            while (true)
            {
                Console.Write("Press a key: ");
                ConsoleKeyInfo keyInfo = Console.ReadKey();

                FireworkEnvironment fireworkEnv = new FireworkEnvironment();

                stopwatch.Start();

                // Add each firework to the environemtn
                for (int i = 0; i < 20; i++)
                {
                    fireworkEnv.AddFireworks(new Firework(10, 10, new Colour(1, 2, 3), new ExplosionPattern()));
                }

                // Check firework lifespa

                fireworkEnv.UpdateFireworks();

                Console.WriteLine("Time: " + stopwatch.ElapsedMilliseconds);
           ;
            }

        }

    }

}


