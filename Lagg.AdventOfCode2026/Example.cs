using System;
using System.Collections.Generic;
using System.Text;

namespace Lagg.AdventOfCode2026;

public readonly struct Example<T> where T : IEquatable<T> {
	public readonly string Input;
	public readonly T Solution;
	public Example() { throw new UnreachableException(); }
	public Example(string input, T solution) { this.Input = input; this.Solution = solution; }

	public bool Test(Func<string, T> solver) {
		T result = solver(this.Input);
		return result.Equals(this.Solution);
	}

	public bool Test<TParsed>(Func<string, TParsed> parser, Func<TParsed, T> solver, out T result) {
		TParsed parsed = parser(this.Input);
		result = solver(parsed);
		return result.Equals(this.Solution);
	}
}
