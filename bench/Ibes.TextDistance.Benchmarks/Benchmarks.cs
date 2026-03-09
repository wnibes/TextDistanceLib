#pragma warning disable CA1812 // Instantiated via BenchmarkDotNet reflection
#pragma warning disable CA1852 // Do not seal benchmark classes; BDN handles them
#pragma warning disable CA1603

using BenchmarkDotNet.Attributes;
using System.Diagnostics.CodeAnalysis;

namespace Ibes.TextDistance.Benchmarks;

[MemoryDiagnoser]
[MarkdownExporterAttribute.GitHub]

[SimpleJob(warmupCount: 1)]
//[SimpleJob(warmupCount: 2, iterationCount: 2, invocationCount: 1000000)]


[SuppressMessage("Security", "CA5394:Do not use insecure randomness", Justification = "Random is used for reproducible benchmark/test data and not for security purposes.")]
public class TextDistanceBenchmarks : IDisposable
{
    [Params(8, 32, 128)]
    public int Length { get; set; }

    [Params(0, 1, 3, 5)]
    public int Edits { get; set; } // Anzahl zufälliger Edits


    private string AValue = "";
    private string BValue = "";
    private DistancePipeline _pipeline = null!;
    private Random _rng = null!;

    [GlobalSetup]
    public void Setup()
    {
        _rng = new Random(12345);
        AValue = RandomAscii(Length);
        BValue = ApplyRandomEdits(AValue, Edits);
        _pipeline = new DistancePipeline();
    }

    [GlobalCleanup]
    public void Cleanup() => Dispose();

    // Implement full dispose pattern to satisfy CA1063
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _pipeline?.Dispose();
            _pipeline = null!;
        }
        // If there were unmanaged resources, they would be released when disposing is false.
    }

    [Benchmark(Baseline = true)]
    public int LevenshteinBaseline()
        => Levenshtein.Distance(AValue, BValue);

    [Benchmark]
    public int DamerauOSA()
        => DamerauLevenshtein.Distance(AValue, BValue);

    [Benchmark]
    public int PipelineLevenshtein()
        => _pipeline.DistanceLevenshtein(AValue, BValue);

    [Benchmark]
    public int PipelineDamerauOSA()
        => _pipeline.DistanceDamerauOSA(AValue, BValue);

    [Benchmark]
    public int UkkonenK2()
        => Ukkonen.Distance(AValue, BValue, maxDistance: 2);

    [Benchmark]
    public int UkkonenK5()
        => Ukkonen.Distance(AValue, BValue, maxDistance: 5);

    private static string RandomAscii(int len)
    {
        var rng = new Random(42);
        var chars = new char[len];
        for (int i = 0; i < len; i++)
            chars[i] = (char)rng.Next(97, 123); // a..z
        return new string(chars);
    }

    private string ApplyRandomEdits(string s, int edits)
    {
        var a = s.AsSpan().ToArray().ToList();
        for (int k = 0; k < edits; k++)
        {
            if (a.Count == 0)
            {
                a.Add((char)_rng.Next(97, 123));
                continue;
            }

            int op = _rng.Next(3); // 0=insert,1=delete,2=subst
            int pos = _rng.Next(a.Count);

            switch (op)
            {
                case 0: a.Insert(pos, (char)_rng.Next(97, 123)); break;
                case 1: a.RemoveAt(pos); break;
                case 2: a[pos] = (char)_rng.Next(97, 123); break;
            }
        }
        return new string(a.ToArray());
    }
}

#pragma warning restore CA1812
#pragma warning restore CA1852
#pragma warning restore CA1603
