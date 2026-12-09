using Lagg.AdventOfCode2026.Util;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Text;

namespace Lagg.AdventOfCode2026;

public static class Day3 {
	public static string DataFilePath => Path.Join(Path.GetDirectoryName(Environment.ProcessPath!), "data", "day3.txt");
	public static string Data => IoUtils.ReadAllText(DataFilePath, Encoding.UTF8);

	public static readonly ReadOnlyMemory<Example<uint>> ExamplesPart1 = new Example<uint>[]{
		new("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", 1),
		new(".#..#\r\n.....\r\n.....\r\n.#..#\r\n.....", 1),
		new(".....\r\n.....\r\n.##..\r\n.##..\r\n.....", 1),
		new("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", 1),
		new("#..#\r\n.##.\r\n.##.\r\n#..#", 2),
		new("#...#\r\n.....\r\n..#.#\r\n.....\r\n#.#.#", 2),
		new("#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", 2),
		new(".##..\r\n.##.#\r\n.....\r\n#.##.\r\n..##.", 2),
		new("#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", 5),
		new("#####\r\n#####\r\n#####\r\n#####\r\n#####", 30),
	};

	public static readonly ReadOnlyMemory<Example<uint>> ExamplesPart2 = new Example<uint>[] {
		new("#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######",196),
		new("....#..\r\n.......\r\n#......\r\n.......\r\n......#\r\n.......\r\n..#....",1),
		new("..#..\r\n.....\r\n#...#\r\n.....\r\n..#..",1),
		new(".#...\r\n....#\r\n.....\r\n#....\r\n...#.",1),
		new("#...#\r\n.....\r\n.....\r\n.....\r\n#...#",1),
		new("....#..\r\n.......\r\n#......\r\n.......\r\n......#\r\n.......\r\n..#....",1),
		new("#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#",6),
		new("..#....\r\n....#..\r\n.#....#\r\n...#...\r\n#....#.\r\n..#....\r\n....#..",6),
		new("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#",5),
	};

	[StructLayout(LayoutKind.Explicit)]

	public struct Position : IEquatable<Position> {
		[FieldOffset(0)]
		public required int X;
		[FieldOffset(sizeof(int))]
		public required int Y;

		public Vector64<int> ToVector() => Vector64.Create(this.X, this.Y);
		public static Position FromVector(Vector64<int> vec) => new Position() { X = vec[0], Y = vec[1] };

		public static implicit operator Vector64<int>(Position pos) => pos.ToVector();
		public static implicit operator Position(Vector64<int> vec) => Position.FromVector(vec);

		public static Position operator +(Position a, Position b) => new() { X = a.X + b.X, Y = a.Y + b.Y };
		public static Position operator -(Position a, Position b) => new() { X = a.X - b.X, Y = a.Y - b.Y };

		public static bool operator ==(Position a, Position b) => a.X == b.X && a.Y == b.Y;
		public static bool operator !=(Position a, Position b) => a.X != b.X || a.Y != b.Y;

		public static int DistanceSquared(Position a, Position b) {
			Vector64<int> va = a;
			Vector64<int> vb = b;
			Vector64<int> vd = va - vb;
			Vector64<int> vd2 = vd * vd;
			Debug.Assert(vd2[0] >= 0);
			Debug.Assert(vd2[1] >= 0);
			return vd2[0] + vd2[1];
		}
		public int DistanceSquaredTo(Position b) => DistanceSquared(this, b);
		public static Vector64<int> Direction(Position from, Position to) {
			Vector64<int> vecrsp = to.ToVector() - from.ToVector();
			return Vector64.Create(int.Sign(vecrsp[0]), int.Sign(vecrsp[1]));
		}
		public Vector64<int> DirectionTo(Position to) => Direction(this, to);


		public override string ToString() {
			return $"{{X={this.X:0}, Y={this.Y:0}}}";
		}

		public bool Equals(Position other) => this == other;
		public override bool Equals(object? obj) => obj is Position pos && this.Equals(pos);
	}

	public interface IQuadrilateral {
		public Position TopLeft { get; }
		public Position TopRight { get; }
		public Position BottomLeft { get; }
		public Position BottomRight { get; }
	}
	public struct GridAlignedSquare : IQuadrilateral {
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

		public static GridAlignedSquare Create(int x, int y, int size) {
			return new GridAlignedSquare() {
				Position = new Position() { X = x, Y = y },
				Size = size
			};
		}
	}
	public struct ArbitrarySquare : IQuadrilateral {

		public Position _TopLeft;
		public Position _TopRight;
		public Position _BottomLeft;
		public Position _BottomRight;

		public Position TopLeft { get => this._TopLeft; }
		public Position TopRight { get => this._TopRight; }
		public Position BottomLeft { get => this._BottomLeft; }
		public Position BottomRight { get => this._BottomRight; }

		public ArbitrarySquare(GridAlignedSquare gridAligned, int rotateBy = 0) {
			this._TopLeft = gridAligned.TopLeft;
			this._TopRight = gridAligned.TopRight;
			this._BottomLeft = gridAligned.BottomLeft;
			this._BottomRight = gridAligned.BottomRight;
			if (rotateBy != 0) { this.Rotate(rotateBy); }
		}

		public void Rotate(int rotateBy) {
			this._TopLeft.X += rotateBy;
			this._TopRight.Y += rotateBy;
			this._BottomLeft.Y -= rotateBy;
			this._BottomRight.X -= rotateBy;
		}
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

		public IEnumerable<Position> TreePositions {
			get {
				for (int x = 0; x < this.Width; x++) {
					for (int y = 0; y < this.Height; y++) {
						if (this[x, y] == ForestCellState.Tree) {
							yield return new Position() { X = x, Y = y };
						}
					}
				}
			}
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
		public bool CheckSquare(IQuadrilateral square) {
			Position topLeft = square.TopLeft;
			Position topRight = square.TopRight;
			Position bottomLeft = square.BottomLeft;
			Position bottomRight = square.BottomRight;
			ReadOnlySpan<int> Xs = [topLeft.X, topRight.X, bottomLeft.X, bottomRight.X];
			ReadOnlySpan<int> Ys = [topLeft.Y, topRight.Y, bottomLeft.Y, bottomRight.Y];
			int left = Xs.Min();
			int right = Xs.Max();
			int top = Ys.Min();
			int bottom = Ys.Max();
			return
				// Check in range
				(left >= 0) &&
				(right < this.Width) &&
				(top >= 0) &&
				(bottom < this.Height) &&
				// Check Cell States
				(this[topLeft] == ForestCellState.Tree) &&
				(this[topRight] == ForestCellState.Tree) &&
				(this[bottomLeft] == ForestCellState.Tree) &&
				(this[bottomRight] == ForestCellState.Tree);
		}

		public override string ToString() {
			// TODO I can precalc the string size, so i can just allocate the entire string and modify it
			StringBuilder sb = new();
			for (int x = 0; x < this.Width; x++) {
				if (x > 0) { _ = sb.Append('\n'); }
				for (int y = 0; y < this.Height; y++) {
					char c = this.Grid[x, y] ? '#' : '.';
					_ = sb.Append(c);
				}
			}
			return sb.ToString();
		}

	}

	#region Part 1
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static uint SolvePart1(Forest forest) => SolvePart1_v1(forest);

	public static uint SolvePart1_v1(Forest forest) {
		GridAlignedSquare square = new() {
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
		return s1;
	}

	#endregion

	#region Part 2
	public static uint SolvePart2(Forest forest) => SolvePart2_v1(forest);
	public static uint SolvePart2_v1(Forest forest) {
		// A countable square can more broadly be defined as: Each corner is the same exact distance from each other.
		// I can use integer distance^2 instead of actual distance

		// For each tree position;
		// If 3 other (IE. not equal) tree positions exists that satisfy (b.X >= a.X && b.Y >= a.Y) have the exact same distance,
		// i found myself a square
		Console.WriteLine("Solving Day3 part 2 for forest:\n{0}", forest.ToString());

		int maxSize = int.Min(forest.Width, forest.Height);
		int maxRotate = int.Min(forest.Width, forest.Height) / 2;
		uint solution = 0;

		Position[] positions = forest.TreePositions.ToArray();
		foreach (Position topLeft in positions) {
			var close_corners = positions
				.Where(p => p.X > topLeft.X || p.Y > topLeft.Y)
				.GroupBy(p => topLeft.DistanceSquaredTo(p))
				.Where(grp => grp.Count() == 2)
				.Select(grp => (grp.Key, grp.ToArray()))
				.ToArray();
			foreach (var tuple in close_corners) {
				var ccp = tuple.Item2;
				Position ccR;
				Position ccL;
				if (ccp[0].Y < ccp[1].Y || ccp[0].X > ccp[1].Y) {
					ccR = ccp[0];
					ccL = ccp[1];
				} else {
					ccR = ccp[1];
					ccL = ccp[0];
				}

				Position[] valid_far_corners = positions
					.Where(p => p != topLeft)
					.Where(p => ccR.DistanceSquaredTo(p) == tuple.Key)
					.Where(p => ccL.DistanceSquaredTo(p) == tuple.Key)
					.ToArray();
				Debug.Assert(valid_far_corners.Length <= 1);
				if (valid_far_corners.Length == 1) {
					solution += 1;
				}
			}
		}
		return solution;
	}
	#endregion

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static (uint s1, uint s2) Solve(string input) {
		Forest forest = Forest.ParseInputString(input);
		uint s1 = SolvePart1_v1(forest);
		uint s2 = SolvePart2_v1(forest);
		return (s1, s2);
	}
}