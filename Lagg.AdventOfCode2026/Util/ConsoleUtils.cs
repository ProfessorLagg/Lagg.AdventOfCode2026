using Lagg.AdventOfCode2026;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Lagg.AdventOfCode2026.Util;

public static class ConsoleUtils {
	private static ConcurrentDictionary<int, string> Erasers = new();
	public static void CleanCurrentLine() {
		int eraserW = int.Max(Console.WindowWidth, Console.BufferWidth);
		string eraser = Erasers.GetOrAdd(eraserW, (k) => new string(' ', k));
		(int Left, int Top) prePos = Console.GetCursorPosition();
		try {
			Console.CursorLeft = 0;
			Console.Write(eraser);
		} finally {
			Console.SetCursorPosition(prePos.Left, prePos.Top);
		}
	}
	public static void Pause(string message = "Press any key to continue...") {
		if (Console.CursorLeft != 0) { Console.SetCursorPosition(0, Console.CursorTop + 1); }
		Console.Write(message);
		_ = Console.ReadLine();
		CleanCurrentLine();
	}
}
