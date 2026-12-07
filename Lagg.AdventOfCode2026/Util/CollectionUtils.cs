using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lagg.AdventOfCode2026.Util;

public static class CollectionUtils {
	extension<T>(ReadOnlySpan<T> span) {
		// TODO Summary
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int IndexOf(T find, int offset, IEqualityComparer<T>? comparer = null) {
			int idx = span.Slice(offset).IndexOf(find, comparer);
			return idx < 0
				? idx
				: idx + offset;
		}
	}

	extension<T>(List<T> @this) {
		public bool Pop(out T item) {
			if (@this is List<T> list) {
				int cnt = list.Count;
				if (cnt > 0) {
					item = list[cnt - 1];
					list.RemoveAt(cnt - 1);
					return true;
				}
			}
			item = default(T);
			return false;
		}
	}
}

public readonly ref struct Span2D<T> {
	private readonly Span<T> Values;
	public readonly int Width;
	public readonly int Height;
	public readonly int Count;

	public T this[int x, int y] {
		get {
			this.ValidateXY(x, y);
			return this.GetUnchecked(x, y);
		}
		set {
			this.ValidateXY(x, y);
			this.SetUnchecked(x, y, value);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T GetUnchecked(int x, int y) => this.Values[unchecked(x * y)];

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetUnchecked(int x, int y, T value) => this.Values[unchecked(x * y)] = value;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ValidateXY(int x, int y) {
		if (x < 0) { throw new ArgumentOutOfRangeException($"expected {nameof(x)} >= 0, but found {x:0}"); }
		if (x >= Width) { throw new ArgumentOutOfRangeException($"expected {nameof(x)} < {this.Width:0}, but found {x:0}"); }
		if (y < 0) { throw new ArgumentOutOfRangeException($"expected {nameof(y)} >= 0, but found {y}"); }
		if (y >= Height) { throw new ArgumentOutOfRangeException($"expected {nameof(y)} < {this.Height:0}, but found {y:0}"); }
	}

	private static void ValidateWH(int w, int h) {
		if (w < 0) { throw new ArgumentOutOfRangeException($"expected {nameof(w)} >= 0, but found {w:0}"); }
		if (h < 0) { throw new ArgumentOutOfRangeException($"expected {nameof(h)} >= 0, but found {h:0}"); }

		const uint i32max = int.MaxValue;
		uint wu = unchecked((uint)w);
		uint hu = unchecked((uint)h);
		uint max_h = MathUtils.DivCeilUInt(i32max, wu);
		if (hu > max_h) { throw new ArgumentOutOfRangeException($"expected {nameof(h)} <= {max_h:0}, but found {h:0}"); }
	}

	public Span2D(int w, int h) {
		ValidateWH(w, h);

		this.Width = w;
		this.Height = h;
		this.Count = w * h;
		this.Values = new T[this.Count];
	}
}