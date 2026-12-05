using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

using Lagg.AdventOfCode2026.Util;

namespace Lagg.AdventOfCode2026;

public static class Day1 {
	public const string InputUri = @"https://adventofcode.com/2026/day/1/input";
	public const string ExampleInput = "57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76";
	public const long ExampleSolution1 = 186276;
	public const long ExampleSolution2 = 193050;
	private ref struct TopN {
		private readonly Span<int> _Top;
		public ReadOnlySpan<int> Values => this._Top.Slice(0, this.Count);
		public readonly int N;
		private int Count;

		public TopN() => throw new NotImplementedException();
		public TopN(int n) {
			ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(n, 0, nameof(n));
			this.N = n;
			this.Count = 0;
			this._Top = new int[this.N];
			this._Top.Fill(int.MinValue);
		}

		public void Add(int val) {
			unchecked {
				for (int i = 0; i < this.N; i++) {
					if (this._Top[i] < val) {
						int prev = this._Top[i];
						this._Top[i] = val;
						val = prev;
						Debug.Assert(this.Count >= 0);
						this.Count = int.Max(this.Count, i);
						Debug.Assert(this.Count <= this.N);
					}
				}
			}
		}
	}
	public static (long solution1, long solution2) SolveV1(string input, int n = 3) {
		long[] nums = input
			.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
			.Select(long.Parse)
			.GroupBy(n => n)
			.OrderByDescending(grp => grp.Count())
			.Select(grp => grp.Key)
			.ToArray();
		return (nums.Take(n).Product(), nums.TakeLast(n).Product());
	}
	public static (long solution1, long solution2) SolveV2(string input, int n = 3) {
		ReadOnlySpan<int> nums = input
			.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
			.Select(int.Parse)
			.GroupBy(n => n)
			.OrderByDescending(grp => grp.Count())
			.Select(grp => grp.Key)
			.ToArray();
		int s1 = 1;
		int s2 = 1;
		int len = nums.Length;
		for (int i = 0; i < n; i++) {
			s1 *= nums[i];
			s2 *= nums[len - 1 - i];
		}
		return (s1, s2);
	}



	public static (long solution1, long solution2) SolveV3(string input, int n = 3) {
		Span<string> strs = input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
		Dictionary<int, int> counts = new();
		foreach (string str in strs) {
			int num = int.Parse(str);
			ref int vr = ref CollectionsMarshal.GetValueRefOrAddDefault(counts, num, out bool exists);
			Debug.Assert(exists || vr == 0);
			vr += 1;
		}
		int len = counts.Count;
		Span<KeyValuePair<int, int>> kvps = counts.ToArray();
		kvps.Sort((a, b) => b.Value - a.Value);
		int s1 = 1;
		int s2 = 1;
		for (int i = 0; i < n; i++) {
			s1 *= kvps[i].Key;
			s2 *= kvps[len - 1 - i].Key;
		}
		return (s1, s2);
	}
	public static (long solution1, long solution2) SolveV4(string input, int n = 3) {
		Span<string> strs = input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
		Dictionary<ushort, ushort> counts = new();
		foreach (string str in strs) {
			ushort num = ushort.Parse(str);
			ref ushort vr = ref CollectionsMarshal.GetValueRefOrAddDefault(counts, num, out bool exists);
			Debug.Assert(exists || vr == 0);
			vr += 1;
		}
		int len = counts.Count;
		Span<KeyValuePair<ushort, ushort>> kvps = counts.ToArray();
		kvps.Sort((a, b) => b.Value - a.Value);
		long s1 = 1;
		long s2 = 1;
		for (int i = 0; i < n; i++) {
			s1 *= kvps[i].Key;
			s2 *= kvps[len - 1 - i].Key;
		}
		return (s1, s2);
	}
	public static (long solution1, long solution2) SolveV5(string input, int n = 3) {
		Dictionary<ushort, ushort> counts = new();
		long s1 = 1;
		long s2 = 1;
		unchecked {
			ReadOnlySpan<char> chars = input;
			foreach (Range range in chars.Split('\n')) {
				ReadOnlySpan<char> slice = chars[range].Trim();
				if (slice.Length > 0) {
					ushort num = ushort.Parse(slice);
					ref ushort vr = ref CollectionsMarshal.GetValueRefOrAddDefault(counts, num, out bool exists);
					Debug.Assert(exists || vr == 0);
					vr += 1;
				}
			}
			int count = counts.Count;
			Span<KeyValuePair<ushort, ushort>> kvps = counts.ToArray();
			kvps.Sort((a, b) => b.Value - a.Value);
			for (int i = 0; i < n; i++) {
				s1 *= kvps[i].Key;
				s2 *= kvps[count - 1 - i].Key;
			}
		}
		return (s1, s2);
	}
	public static (long solution1, long solution2) SolveV6(string input, int n = 3) {
		Dictionary<ushort, ushort> counts = new();
		// Span<ushort> counts = stackalloc ushort[1000];
		long s1 = 1;
		long s2 = 1;
		unchecked {
			ReadOnlySpan<char> chars = input;
			foreach (Range range in chars.Split('\n')) {
				ReadOnlySpan<char> slice = chars[range].Trim();
				ushort num = 0;
				switch (slice.Length) {
					case 0: continue;
					case 1:
						num += (ushort)(slice[0] - '0');
						break;
					case 2:
						num += (ushort)((slice[0] - '0') * 10);
						num += (ushort)(slice[1] - '0');
						break;
					case 3:
						num += (ushort)((slice[0] - '0') * 100);
						num += (ushort)((slice[1] - '0') * 10);
						num += (ushort)(slice[2] - '0');
						break;
					default: throw new UnreachableException();
				}
				ref ushort vr = ref CollectionsMarshal.GetValueRefOrAddDefault(counts, num, out bool exists);
				Debug.Assert(exists || vr == 0);
				vr += 1;
			}
			int count = counts.Count;
			Span<KeyValuePair<ushort, ushort>> kvps = counts.ToArray();
			kvps.Sort((a, b) => b.Value - a.Value);
			for (int i = 0; i < n; i++) {
				s1 *= kvps[i].Key;
				s2 *= kvps[count - 1 - i].Key;
			}
		}
		return (s1, s2);
	}
	private record struct NumCount(ushort Number, ushort Count);
	public static (long solution1, long solution2) SolveV7(string input, int n = 3) {
		ReadOnlySpan<char> chars = input;
		unchecked {

			const int numMax = 999;
			Span<NumCount> ncs = stackalloc NumCount[numMax];
			Debug.Assert(ncs.Sum(nc => nc.Number) == 0);
			Debug.Assert(ncs.Sum(nc => nc.Count) == 0);
			int count = 0;

			foreach (Range range in chars.Split('\n')) {
				ReadOnlySpan<char> slice = chars[range].Trim();
				int idx = 0;
				switch (slice.Length) {
					case 0: continue;
					case 1:
						idx += slice[0] - '0';
						break;
					case 2:
						idx += (slice[0] - '0') * 10;
						idx += slice[1] - '0';
						break;
					case 3:
						idx += (slice[0] - '0') * 100;
						idx += (slice[1] - '0') * 10;
						idx += slice[2] - '0';

						break;
					default: throw new UnreachableException();
				}
				if (ncs[idx].Number != idx) {
					ncs[idx].Number = unchecked((ushort)idx);
					count += 1;
				}
				ncs[idx].Count += 1;
			}
			ncs.Sort((a, b) => unchecked((int)b.Count - (int)a.Count));

			Span<NumCount> nums = ncs.Slice(0, count);
			long s1 = 1;
			long s2 = 1;
			for (int i = 0; i < n; i++) {
				s1 *= nums[i].Number;
				s2 *= nums[count - 1 - i].Number;
			}
			return (s1, s2);
		}
	}




	public static (long solution1, long solution2) Solve(string input, int n = 3) => SolveV6(input, n);
	public static string DataFilePath => Path.Join(Path.GetDirectoryName(Environment.ProcessPath!), "data", "day1.txt");
	public static string Data => IoUtils.ReadAllText(DataFilePath, Encoding.UTF8);
}
