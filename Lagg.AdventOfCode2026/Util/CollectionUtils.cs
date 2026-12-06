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
