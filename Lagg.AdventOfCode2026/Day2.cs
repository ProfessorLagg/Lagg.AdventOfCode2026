using Lagg.AdventOfCode2026.Util;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text;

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
	private const uint WColorCount = 6;
	private sealed class WIterator {
		private uint _StepsTaken = 0;
		public uint StepsTaken => this._StepsTaken;
		public WColor CurrentWColor => unchecked((WColor)this.CurrentWIndex);
		public byte CurrentWIndex => unchecked((byte)(this._StepsTaken % WColorCount));
		public void MoveToWColorV1(WColor wColor) {
			do { this._StepsTaken += 1; } while (this.CurrentWColor != wColor);
		}
		public void MoveToWColor(WColor wColor) {
			this._StepsTaken += this.DistToWColor(wColor);
		}
		public byte DistToWColor(WColor wColor) {
			byte offset = unchecked((byte)((this._StepsTaken + 1) % WColorCount));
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



	private static WColor[] ParseInput(string input) {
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
	public static void RearrangeProgramForMaxDist(ref WColor[] program) {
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
	public static (uint s1, uint s2) Solve(string input) {
		WColor[] program = ParseInput(input);
		uint s1 = MeasureProgramStepsV1(program);

		RearrangeProgramForMaxDist(ref program);
		uint s2 = MeasureProgramStepsV1(program);

		return (s1, s2);
	}
}
