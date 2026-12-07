using Lagg.AdventOfCode2026.Util;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lagg.AdventOfCode2026;

public static class Day3 {
	public static string DataFilePath => Path.Join(Path.GetDirectoryName(Environment.ProcessPath!), "data", "day3.txt");
	public static string Data => IoUtils.ReadAllText(DataFilePath, Encoding.UTF8);

	public const string ExampleInput1 = "#...#\r\n.....\r\n.....\r\n.....\r\n#...#";
	public const uint ExampleSolution1 = 1;
	public const string ExampleInput2 = ".#..#\r\n.....\r\n.....\r\n.#..#\r\n.....";
	public const uint ExampleSolution2 = 1;
	public const string ExampleInput3 = ".....\r\n.....\r\n.##..\r\n.##..\r\n.....";
	public const uint ExampleSolution3 = 1;
	public const string ExampleInput4 = "#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#";
	public const uint ExampleSolution4 = 1;

	public const string ExampleInput5 = "#..#\r\n.##.\r\n.##.\r\n#..#";
	public const uint ExampleSolution5 = 2;
	public const string ExampleInput6 = "#...#\r\n.....\r\n..#.#\r\n.....\r\n#.#.#";
	public const uint ExampleSolution6 = 2;
	public const string ExampleInput7 = "#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#";
	public const uint ExampleSolution7 = 2;
	public const string ExampleInput8 = ".##..\r\n.##.#\r\n.....\r\n#.##.\r\n..##.";
	public const uint ExampleSolution8 = 2;

	public const string ExampleInput9 = "#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#";
	public const uint ExampleSolution9 = 5;

	public const string ExampleInput10 = "#####\r\n#####\r\n#####\r\n#####\r\n#####";
	public const uint ExampleSolution10 = 30;

	public struct Position {
		public required int X;
		public required int Y;
	}
	public struct Square {
		public required Position Position;
		public required int Size;
		public int Top => this.Position.Y;
		public int Left => this.Position.X;
		public int Bottom => this.Position.Y + this.Size;
		public int Right => this.Position.X + this.Size;
		public Position TopLeft => new() { Y = this.Top, X = this.Left };
		public Position TopRight => new() { Y = this.Top, X = this.Right };
		public Position BottomLeft => new() { Y = this.Bottom, X = this.Left };
		public Position BottomRight => new() { Y = this.Bottom, X = this.Right };
	}

	public enum ForestCellState : byte { Ground = 0, Tree = 1 }
	public sealed class Forest {
		private readonly bool[,] Grid;
		public readonly int Width;
		public readonly int Height;

		public ForestCellState this[int x, int y] {
			get => (ForestCellState)Unsafe.BitCast<bool, byte>(this.Grid[x, y]);
			private set => this.Grid[x, y] = Unsafe.BitCast<byte, bool>((byte)value);
		}
		public ForestCellState this[Position pos] {
			get => this[pos.X, pos.Y];
			private set => this[pos.X, pos.Y] = value;
		}

		private Forest(int w, int h) {
			Debug.Assert(Unsafe.BitCast<bool, byte>(false) == 0);
			Debug.Assert(Unsafe.BitCast<byte, bool>(0) == false);
			Debug.Assert(Unsafe.BitCast<bool, byte>(true) == 1);
			Debug.Assert(Unsafe.BitCast<byte, bool>(1) == true);
			this.Width = w;
			this.Height = h;
			this.Grid = new bool[w, h];
		}

		public static Forest ParseInputString(string input) {
			ReadOnlySpan<string> rows = input.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
			int w = rows[0].Length;
			int h = rows.Length;
			Forest rsp = new Forest(w, h);
			for (int y = 0; y < h; y++) {
				ReadOnlySpan<char> rowSpan = rows[y];
				Debug.Assert(rowSpan.Length == w);
				for (int x = 0; x < w; x++) {
					rsp[x, y] = rowSpan[x] switch {
						'.' => ForestCellState.Ground,
						'#' => ForestCellState.Tree,
						_ => throw new ArgumentException($"Expected '.' or '#', but found {rowSpan[x]}"),
					};
				}
			}
			return rsp;
		}

		public bool CheckSquare(Square square) {
			return
				// Check in range
				(square.Left >= 0) &&
				(square.Right < this.Width) &&
				(square.Top >= 0) &&
				(square.Bottom < this.Height) &&
				// Check Cell States
				(this[square.TopLeft] == ForestCellState.Tree) &&
				(this[square.TopRight] == ForestCellState.Tree) &&
				(this[square.BottomLeft] == ForestCellState.Tree) &&
				(this[square.BottomRight] == ForestCellState.Tree);
		}
	}
	public static (uint s1, uint s2) SolveV1(Forest forest) {
		Square square = new() {
			Position = new() { X = 0, Y = 0 },
			Size = 1
		};
		int maxSize = int.Min(forest.Width, forest.Height);
		uint s1 = 0;
		while (square.Position.X < forest.Width) {
			square.Position.Y = 0;
			while (square.Position.Y < forest.Height) {
				for (int size = 1; size <= maxSize; size++) {
					square.Size = size;
					bool isSquare = forest.CheckSquare(square);
					s1 += Unsafe.BitCast<bool, byte>(isSquare);
				}
				square.Position.Y += 1;
			}
			square.Position.X += 1;
		}
		return (s1, 0);
	}
	public static (uint s1, uint s2) Solve(string input) {
		Forest forest = Forest.ParseInputString(input);
		return SolveV1(forest);
	}
}