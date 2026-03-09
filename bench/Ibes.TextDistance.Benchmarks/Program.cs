#pragma warning disable CA1852 // Do not seal benchmark classes; BDN handles them

using BenchmarkDotNet.Running;

namespace Ibes.TextDistance.Benchmarks
{
    internal class Program
    {
        static void Main(string[] args)
        {

#pragma warning disable CA1303 // Literal strings for console output are intentional (not localized)
            Console.WriteLine("Running benchmarks...");
#pragma warning restore CA1303

            //BenchmarkRunner.Run(typeof(Program).Assembly);
            //BenchmarkRunner.Run<TextDistanceBenchmarks>();
            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

#pragma warning disable CA1303 // Literal strings for console output are intentional (not localized)
            Console.WriteLine("Benchmarks completed.");
#pragma warning restore CA1303

        }
    }
}

#pragma warning restore CA1852
