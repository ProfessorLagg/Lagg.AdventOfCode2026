using Lagg.AdventOfCode2026.Util;

using BenchmarkDotNet.Running;

using System.Diagnostics;
using System.Text;

namespace Lagg.AdventOfCode2026;

internal class Program {
	static void Main() {
		(long s1, long s2) = Day1.Solve(AdventOfCode2026.Day1.Data);
		Console.WriteLine("Day 1\n\tSolution 1 = {0}\n\tSolution 2 = {1}", s1, s2);
		ConsoleUtils.Pause();
	}
}
