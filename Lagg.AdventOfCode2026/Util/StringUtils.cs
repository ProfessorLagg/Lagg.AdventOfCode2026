using System;
using System.Collections.Generic;
using System.Text;

namespace Lagg.AdventOfCode2026.Util;

public static class Encodings {
	/// <summary>Regular UTF-8, without BOM (unlike <see cref="Encoding.UTF8"/>)</summary>
	public static readonly Encoding UTF8 = new UTF8Encoding(false, true);
	public static readonly Encoding UTF8Bom = new UTF8Encoding(true, true);
}

public static class StringUtils {


	public const StringSplitOptions DefaultStringSplitOptions = StringSplitOptions.None;
	public const StringComparison DefaultStringComparison = StringComparison.Ordinal;
	extension(string @this) {
		public IEnumerable<string> SplitIterated(string splitOn, StringSplitOptions options = DefaultStringSplitOptions, StringComparison comparison = DefaultStringComparison) {
			int left = 0;
			while (left < @this.Length) {
				unchecked {
					int right = @this.IndexOf(splitOn, left, comparison);
					if (right < 0) { right = @this.Length; }
					using DeferredAction _d = new(() => left = int.Min(@this.Length, right + splitOn.Length));
					ReadOnlySpan<char> slice = @this.AsSpan().Slice(0, right).Slice(left);
					if (options.HasFlag(StringSplitOptions.TrimEntries)) { slice = slice.Trim(); }
					if (slice.Length == 0) {
						if (options.HasFlag(StringSplitOptions.RemoveEmptyEntries)) {
							continue;
						} else {
							yield return string.Empty;
						}
					} else {
						yield return new string(slice);

					}
				}
			}
		}
		public IEnumerable<string> SplitIterated(char splitOn, StringSplitOptions options = DefaultStringSplitOptions, StringComparison comparison = DefaultStringComparison) {
			int left = 0;
			while (left < @this.Length) {
				unchecked {
					ReadOnlySpan<char> slice = @this.AsSpan();
					int right = slice.IndexOf(splitOn, left);
					if (right < 0) { right = @this.Length; }
					slice = slice.Slice(0, right).Slice(left);
					using DeferredAction _d = new(() => left = int.Min(@this.Length, right + 1));
					if (options.HasFlag(StringSplitOptions.TrimEntries)) { slice = slice.Trim(); }
					if (slice.Length == 0) {
						if (options.HasFlag(StringSplitOptions.RemoveEmptyEntries)) {
							continue;
						} else {
							yield return string.Empty;
						}
					} else {
						string rsp = new string(slice);
						yield return rsp;

					}
				}
			}
		}
	}
}
