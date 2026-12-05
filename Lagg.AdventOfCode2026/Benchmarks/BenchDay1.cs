using BenchmarkDotNet.Attributes;

using Lagg.AdventOfCode2026;

using System;
using System.Collections.Generic;
using System.Text;

namespace Lagg.AdventOfCode2026.Benchmarks;

[MemoryDiagnoser(false)]
[ReturnValueValidator()]
public class BenchDay1 {
	private string data = Day1.ExampleInput;

	[GlobalSetup()]
	public void GSetup() {
		this.data = Day1.ExampleInput;
	}


	[Benchmark(Baseline = true)] public (long s1, long s2) SolveV1() => Day1.SolveV1(this.data);
	[Benchmark()] public (long s1, long s2) SolveV2() => Day1.SolveV2(this.data);
	[Benchmark()] public (long s1, long s2) SolveV3() => Day1.SolveV3(this.data);
	[Benchmark()] public (long s1, long s2) SolveV4() => Day1.SolveV4(this.data);
	[Benchmark()] public (long s1, long s2) SolveV5() => Day1.SolveV5(this.data);
	[Benchmark()] public (long s1, long s2) SolveV6() => Day1.SolveV6(this.data);
	[Benchmark()] public (long s1, long s2) SolveV7() => Day1.SolveV7(this.data);
}
