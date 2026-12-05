using System;
using System.Collections.Generic;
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
}
