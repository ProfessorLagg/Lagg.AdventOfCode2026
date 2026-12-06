using Lagg.AdventOfCode2026.Util;

using BenchmarkDotNet.Running;

using System.Diagnostics;
using System.Text;

namespace Lagg.AdventOfCode2026;

internal class Program {
	static void Main() {
		(long s1_1, long s1_2) = Day1.Solve(Day1.Data);
		Console.WriteLine("Day 1\n\tSolution 1 = {0}\n\tSolution 2 = {1}", s1_1, s1_2);

		(uint s2_1, uint s2_2) = Day2.Solve(Day2.Data);
		Console.WriteLine("Day 2\n\tSolution 1 = {0}\n\tSolution 2 = {1}", s2_1, s2_2);
	}
}
