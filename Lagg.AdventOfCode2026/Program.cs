using Lagg.AdventOfCode2026.Util;

using BenchmarkDotNet.Running;

using System.Diagnostics;
using System.Text;

namespace Lagg.AdventOfCode2026;

internal class Program {
	static void Main() {
		SolveAll();
	}

	static void SolveAll() {
		(long s1_1, long s1_2) = Day1.Solve(Day1.Data);
		Console.WriteLine("Day 1\n\tSolution 1 = {0}\n\tSolution 2 = {1}", s1_1, s1_2);

		(uint s2_1, uint s2_2) = Day2.Solve(Day2.Data);
		Console.WriteLine("Day 2\n\tSolution 1 = {0}\n\tSolution 2 = {1}", s2_1, s2_2);
	}

	private static void DebugDay2() {
		(uint ex1s, _) = Day2.Solve(Day2.ExampleInput1); Debug.Assert(ex1s == Day2.ExampleSolution1);
		(uint ex2s, _) = Day2.Solve(Day2.ExampleInput2); Debug.Assert(ex2s == Day2.ExampleSolution2);
		(uint ex3s, _) = Day2.Solve(Day2.ExampleInput3); Debug.Assert(ex3s == Day2.ExampleSolution3);

		(_, uint ex4s) = Day2.Solve(Day2.ExampleInput4); Debug.Assert(ex4s == Day2.ExampleSolution4);
		(_, uint ex5s) = Day2.Solve(Day2.ExampleInput5); Debug.Assert(ex5s == Day2.ExampleSolution5);
		(_, uint ex7s) = Day2.Solve(Day2.ExampleInput7); Debug.Assert(ex7s == Day2.ExampleSolution7);
	}
}
