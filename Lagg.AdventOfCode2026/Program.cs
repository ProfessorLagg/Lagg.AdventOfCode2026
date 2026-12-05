using Lagg.AdventOfCode2026.Util;

using BenchmarkDotNet.Running;

using System.Diagnostics;
using System.Text;

namespace Lagg.AdventOfCode2026;

internal class Program {
	static void Main() {
		//Day1Solve();
		_ = BenchmarkRunner.Run<Benchmarks.BenchDay1>();
	}


	static void Day1Solve() {
		(long s1ex, long s2ex) = (0, 0);
		(s1ex, s2ex) = AdventOfCode2026.Day1.SolveV7(AdventOfCode2026.Day1.ExampleInput);
		Debug.Assert(s1ex == AdventOfCode2026.Day1.ExampleSolution1);
		Debug.Assert(s2ex == AdventOfCode2026.Day1.ExampleSolution2);

		(long s1, long s2) = AdventOfCode2026.Day1.Solve(AdventOfCode2026.Day1.Data);
		Console.WriteLine("Day 1\n\tSolution 1 = {0}\n\tSolution 2 = {1}", s1, s2);
		ConsoleUtils.Pause();
	}

	static void TestMemoryUtilsSwap() {
		ulong A = 12;
		ulong B = 34;
		ulong a = A;
		ulong b = B;
		a.Swap(ref b);
		Debug.Assert(a == B);
		Debug.Assert(b == A);
	}
	static void TestDefer() {
		ulong value = 0;
		void IncrementValue() {
			unchecked {
				value += 1;
			}
		}

		try {
			using DeferredAction _d = new(IncrementValue);
			throw new Exception("Test Exception");
		} catch {
			IncrementValue();
		} finally {
			IncrementValue();
		}
		Debug.Assert(value == 3);
	}
}
