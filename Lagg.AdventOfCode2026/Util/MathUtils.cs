using Lagg.AdventOfCode2026;

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lagg.AdventOfCode2026.Util;

public static class MathUtils {
	extension<T>(IEnumerable<T> numbers) where T : struct, INumber<T> {
		public T Product() {
			unchecked {
				T rsp = T.One;
				foreach (T n in numbers) { rsp *= n; }
				return rsp;
			}
		}

		public T Sum() {
			unchecked {
				T rsp = T.Zero;
				foreach (T n in numbers) { rsp += n; }
				return rsp;
			}
		}
	}

	extension<Tk, T>(IEnumerable<Tk> values) where T : struct, INumber<T> {
		public T Product(Func<Tk, T> selector) {
			unchecked {
				T rsp = T.One;
				foreach (Tk n in values) { rsp *= selector(n); }
				return rsp;
			}
		}
		public T Sum(Func<Tk, T> selector) {
			unchecked {
				T rsp = T.Zero;
				foreach (Tk n in values) { rsp += selector(n); }
				return rsp;
			}
		}
	}

	extension<T>(ReadOnlySpan<T> numbers) where T : struct, INumber<T> {
		public T Max() {
			int len = numbers.Length;
			ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(len, 0);
			T rsp = numbers[0];
			for (int i = 1; i < len; i++) { rsp = T.Max(rsp, numbers[i]); }
			return rsp;
		}
		public T Min() {
			int len = numbers.Length;
			ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(len, 0);
			T rsp = numbers[0];
			for (int i = 1; i < len; i++) { rsp = T.Min(rsp, numbers[i]); }
			return rsp;
		}

		public T Product() {
			unchecked {
				T rsp = T.One;
				foreach (T n in numbers) { rsp *= n; }
				return rsp;
			}
		}
		public T Sum() {
			unchecked {
				T rsp = T.Zero;
				foreach (T n in numbers) { rsp += n; }
				return rsp;
			}
		}
	}

	extension<Tk, T>(ReadOnlySpan<Tk> values) where T : struct, INumber<T> {
		public T Product(Func<Tk, T> selector) {
			unchecked {
				T rsp = T.Zero;
				foreach (Tk n in values) { rsp *= selector(n); }
				return rsp;
			}
		}
		public T Sum(Func<Tk, T> selector) {
			unchecked {
				T rsp = T.Zero;
				foreach (Tk n in values) { rsp += selector(n); }
				return rsp;
			}
		}
	}
}
