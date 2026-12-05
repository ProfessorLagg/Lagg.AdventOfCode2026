using Iced.Intel;

using Lagg.AdventOfCode2026.Util;

using Microsoft.Extensions.Options;

using System;
using System.Collections.Generic;
using System.Text;

namespace Lagg.AdventOfCode2026.Util;

public static class IoUtils {
	public static string ReadAllText(string path, Encoding encoding) {
		const int BufferSize = 64 * 1024;
		// string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options
		using FileStream fs = new(
			path: path,
			mode: FileMode.Open,
			access: FileAccess.Read,
			share: FileShare.Read,
			bufferSize: BufferSize,
			options: FileOptions.SequentialScan
		);
		using StreamReader sr = new(fs, encoding, false, BufferSize);
		return sr.ReadToEnd();
	}
	public static string ReadAllText(string path) => ReadAllText(path, Encodings.UTF8);

}
