using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lagg.AdventOfCode2026.Util;

public static class MemoryUtils {
	extension<T>(ref T refT) where T : struct {
		public void Swap(ref T swapWith) {
			T tmp = refT;
			refT = swapWith;
			swapWith = tmp;
		}
	}
}
