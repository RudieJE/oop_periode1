using System.Diagnostics;

namespace extra_oefening
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize the delta time calculator
            DeltaTimeCalculator deltaTimeCalc = new DeltaTimeCalculator();

            bool running = true; // loop control variable

            while (running) // Main loop
            {
                // 1. Get the time since last frame
                double deltaTime = deltaTimeCalc.GetDeltaTime();

                // 2. Call your logic here (currently just printing deltaTime)
                Console.WriteLine($"Delta time: {deltaTime:F6} seconds");

                // 3. Optional: simulate frame rate (~60 FPS)
                Thread.Sleep(16); // ~16ms per frame

                // 4. Optional: exit loop after some condition
                // For example, stop after 5 seconds
                // running = stopwatch.Elapsed.TotalSeconds < 5; // if using Stopwatch externally

            }
        }

        class DeltaTimeCalculator
        {
            private Stopwatch stopwatch;
            private double lastTime;

            public DeltaTimeCalculator()
            {
                stopwatch = new Stopwatch();
                stopwatch.Start();
                lastTime = stopwatch.Elapsed.TotalSeconds;
            }

            // Call this function every frame to get deltaTime
            public double GetDeltaTime()
            {
                double currentTime = stopwatch.Elapsed.TotalSeconds;
                double deltaTime = currentTime - lastTime;
                lastTime = currentTime;
                return deltaTime;
            }
        }
    }
}

