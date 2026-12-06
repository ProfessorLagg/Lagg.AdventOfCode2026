using Lagg.AdventOfCode2026.Util;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;

using static Lagg.AdventOfCode2026.Day2;

namespace Lagg.AdventOfCode2026;

public static class Day2 {
	public const string ExampleInput1 = "roygbv";
	public const uint ExampleSolution1 = 11;
	public const string ExampleInput2 = "vbgyor";
	public const uint ExampleSolution2 = 30;
	public const string ExampleInput3 = "vvvvvv";
	public const uint ExampleSolution3 = 35;

	public const string ExampleInput4 = "rybryb";
	public const uint ExampleSolution4 = 32;
	public const string ExampleInput5 = "vrvbvg";
	public const uint ExampleSolution5 = 33;
	public const string ExampleInput6 = "groovyyoyo";
	public const uint ExampleSolution6 = 55;
	public const string ExampleInput7 = "roygbvroygbvroygbv";
	public const uint ExampleSolution7 = 103;

	public static string DataFilePath => Path.Join(Path.GetDirectoryName(Environment.ProcessPath!), "data", "day2.txt");
	public static string Data => IoUtils.ReadAllText(DataFilePath, Encoding.UTF8);



	public enum WColor : byte {
		Red = 0,
		Orange = 1,
		Yellow = 2,
		Green = 3,
		Blue = 4,
		Violet = 5,
	}
	private const int WColorCount = 6;
	private static readonly ReadOnlyMemory<WColor> WColorLookup = BuildWColorLookup();
	private static WColor[] BuildWColorLookup() {
		WColor[] wColors = Enum.GetValues<WColor>();
		int wCount = wColors.Length;
		WColor[] rsp = new WColor[wCount * 2];
		Span<WColor> span1 = rsp.AsSpan().Slice(0, wCount);
		Span<WColor> span2 = rsp.AsSpan().Slice(wCount);
		Debug.Assert(span1.Length == wCount);
		Debug.Assert(span2.Length == wCount);
		wColors.AsSpan().CopyTo(span1);
		wColors.AsSpan().CopyTo(span2);
		return rsp;
	}
	private static byte WColorDist(WColor from, WColor to) {
		byte offset = unchecked((byte)((int)from + 1));
		ReadOnlySpan<WColor> slice = WColorLookup.Slice(offset).Span;
		return unchecked((byte)(slice.IndexOf(to) + 1));
	}
	public static readonly byte[,] WColorDistMatrix = BuildWColorDistMatrix();
	private static byte[,] BuildWColorDistMatrix() {
		byte[,] rsp = new byte[WColorCount, WColorCount];
		for (byte f = 0; f < WColorCount; f++) {
			WColor from = (WColor)f;
			for (byte t = 0; t < WColorCount; t++) {
				WColor to = (WColor)t;
				rsp[f, t] = WColorDist(from, to);
			}
		}
		return rsp;
	}


	private sealed class WIterator {
		public uint StepsTaken = 0;
		public WColor CurrentWColor => unchecked((WColor)this.CurrentWIndex);
		public byte CurrentWIndex => unchecked((byte)(this.StepsTaken % WColorCount));
		public void MoveToWColor(WColor wColor) {
			this.StepsTaken += WColorDistMatrix[this.CurrentWIndex, (byte)wColor];
		}
		public byte DistToWColor(WColor wColor) {
			byte offset = unchecked((byte)((this.StepsTaken + 1) % WColorCount));
			ReadOnlySpan<WColor> lookup = WColorLookup.Span.Slice(offset);
			int dist = lookup.IndexOf(wColor) + 1;
			Debug.Assert(dist > 0);
			Debug.Assert(dist <= WColorCount);
			return (byte)dist;
		}
		public WIterator() {
			Debug.Assert(Enum.GetValues<WColor>().Length == WColorCount);
		}
	}



	public static WColor[] ParseInput(string input) {
		ReadOnlySpan<char> chars = input.Trim().ToLowerInvariant();
		int len = chars.Length;
		WColor[] rsp = new WColor[len];
		Span<WColor> rsp_span = rsp;
		for (int i = 0; i < len; i++) {
			rsp_span[i] = chars[i] switch {
				'r' => WColor.Red,
				'o' => WColor.Orange,
				'y' => WColor.Yellow,
				'g' => WColor.Green,
				'b' => WColor.Blue,
				'v' => WColor.Violet,
				_ => throw new ArgumentException($"Invalid character '{rsp_span[i]}'"),
			};
		}
		return rsp;
	}

	public static uint MeasureProgramStepsV1(ReadOnlySpan<WColor> program) {
		int programLen = program.Length;
		WIterator iter = new();
		for (int i = 0; i < programLen; i++) {
			iter.MoveToWColor(program[i]);
		}
		return iter.StepsTaken;
	}
	public static void RearrangeProgramForMaxDistV1(ref WColor[] program) {
		List<WColor> noVisit = [.. program];
		noVisit.Sort();

		WIterator iter = new();
		int pidx = 0;
		while (noVisit.Count > 0) {
			noVisit.Sort((a, b) => iter.DistToWColor(a) - iter.DistToWColor(b));
			Debug.Assert(iter.DistToWColor(noVisit[0]) <= iter.DistToWColor(noVisit[^1]));
			bool popSuccess = noVisit.Pop(out WColor moveTo);
			Debug.Assert(popSuccess);
			iter.MoveToWColor(moveTo);
			program[pidx] = moveTo;
			pidx += 1;
		}
	}
	public static void RearrangeProgramForMaxDistV2(ref WColor[] program) {
		List<WColor> noVisit = [.. program];
		noVisit.Sort();

		WIterator iter = new();
		int pidx = 0;
		while (noVisit.Count > 0) {
			// Sort
			noVisit.Sort((a, b) => iter.DistToWColor(a) - iter.DistToWColor(b));
			Debug.Assert(iter.DistToWColor(noVisit[0]) <= iter.DistToWColor(noVisit[^1]));

			// Pop
			WColor moveTo;
			do { // This loop works because a color is always furthest from itself!
				bool popSuccess = noVisit.Pop(out moveTo);
				Debug.Assert(popSuccess);
				iter.MoveToWColor(moveTo);
				program[pidx] = moveTo;
				pidx += 1;
			} while (noVisit.Count > 0 && noVisit[^1] == moveTo);
		}
	}
	public static void RearrangeProgramForMaxDistV3(ref WColor[] program) {
		List<WColor> noVisit = [.. program];
		WIterator iter = new();
		int pidx = 0;
		while (noVisit.Count > 0) {
			// Sort
			byte cwi = iter.CurrentWIndex;
			noVisit.Sort((a, b) => WColorDistMatrix[cwi, (byte)a] - WColorDistMatrix[cwi, (byte)b]);
			Debug.Assert(iter.DistToWColor(noVisit[0]) <= iter.DistToWColor(noVisit[^1]));

			// Pop
			WColor moveTo;
			do { // This loop works because a color is always furthest from itself!
				bool popSuccess = noVisit.Pop(out moveTo);
				Debug.Assert(popSuccess);
				iter.MoveToWColor(moveTo);
				program[pidx] = moveTo;
				pidx += 1;
			} while (noVisit.Count > 0 && noVisit[^1] == moveTo);
		}
	}
	public static void RearrangeProgramForMaxDistV4(ref WColor[] program) {
		Dictionary<WColor, int> noVisit = program
			.GroupBy(x => x)
			.Select(grp => new KeyValuePair<WColor, int>(grp.Key, grp.Count()))
			.ToDictionary();

		WIterator iter = new();
		int pidx = 0;
		while (noVisit.Count > 0) {
			// Find key
			byte curWIndex = iter.CurrentWIndex;
			WColor moveTo = noVisit.Keys.MaxBy(k => WColorDistMatrix[curWIndex, (byte)k]);
			// Pop Count
			_ = noVisit.Remove(moveTo, out int count);
			// Walk
			for (int i = 0; i < count; i++) {
				iter.MoveToWColor(moveTo);
				program[pidx] = moveTo;
				pidx += 1;
			}
		}
	}
	public static void RearrangeProgramForMaxDistV5(ref WColor[] program) {
		Span<int> counts = stackalloc int[WColorCount];
		Debug.Assert(counts.Sum() == 0);
		HashSet<WColor> noVisit = new();
		foreach (WColor w in program) {
			counts[(int)w] += 1;
			_ = noVisit.Add(w);
		}

		WIterator iter = new();
		int pidx = 0;
		while (noVisit.Count > 0) {
			// Find key
			byte curWIndex = iter.CurrentWIndex;
			WColor moveTo = noVisit.MaxBy(x => WColorDistMatrix[curWIndex, (byte)x]);
			_ = noVisit.Remove(moveTo);

			// Walk
			int count = counts[(int)moveTo];
			for (int i = 0; i < count; i++) {
				iter.MoveToWColor(moveTo);
				program[pidx] = moveTo;
				pidx += 1;
			}
		}
	}
	public static void RearrangeProgramForMaxDistV6(ref WColor[] program) {
		Span<int> counts = stackalloc int[WColorCount];
		Debug.Assert(counts.Sum() == 0);
		foreach (WColor w in program.AsSpan()) { counts[(int)w] += 1; }

		WIterator iter = new();
		int pidx = 0;
		while (true) {
			// Find best un-visited node
			byte iterWI = iter.CurrentWIndex;
			WColor moveTo = 0;
			int moveCount = 0;
			byte bestDist = 0;
			for (byte moveToWi = 0; moveToWi < WColorCount; moveToWi++) {
				int count = counts[moveToWi];
				if (count == 0) continue;
				byte dist = WColorDistMatrix[iterWI, moveToWi];
				if (dist > bestDist) {
					moveTo = (WColor)moveToWi;
					bestDist = dist;
					moveCount = count;
				}
			}
			// Exit loop if all nodes have been visited
			if (bestDist == 0) { break; }
			// Walk
			for (int i = 0; i < moveCount; i++) {
				iter.MoveToWColor(moveTo);
				program[pidx] = moveTo;
				pidx += 1;
			}
			// mark node as visited
			counts[(byte)moveTo] = 0;
		}
	}

	public static (uint s1, uint s2) Solve(string input) {
		WColor[] program = ParseInput(input);
		uint s1 = MeasureProgramStepsV1(program);
		RearrangeProgramForMaxDistV6(ref program);
		uint s2 = MeasureProgramStepsV1(program);
		return (s1, s2);
	}
}
