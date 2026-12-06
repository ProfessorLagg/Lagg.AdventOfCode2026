using BenchmarkDotNet.Attributes;

using Lagg.AdventOfCode2026.Util;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Lagg.AdventOfCode2026.Benchmarks;

[MemoryDiagnoser(false)]
//[ReturnValueValidator()]
[IterationTime(1_234)]
public class BenchDay2 {

	private ReadOnlyMemory<Day2.WColor> InitialProgram;
	private Day2.WColor[] CurrentProgram;
	private int ProgramLength;

	[GlobalSetup]
	public void GSetup() {
		string dataPath = Path.GetFullPath(@".\data\day2.txt");
		string data = IoUtils.ReadAllText(dataPath);
		this.InitialProgram = Day2.ParseInput(data);
		this.ProgramLength = this.InitialProgram.Length * ((Day2.WColorDistMatrix.Length + 1) / (Day2.WColorDistMatrix.Length + 1));
		this.CurrentProgram = new Day2.WColor[this.ProgramLength];
		this.ISetup();
	}

	[IterationSetup]
	public void ISetup() {
		ReadOnlySpan<Day2.WColor> src = InitialProgram.Span;
		src.CopyTo(this.CurrentProgram);
	}

	const int opcount = int.MaxValue;

	[Benchmark()]
	public (uint s1, uint s2) Assert() {
		if (InitialProgram.Span.SequenceEqual(CurrentProgram) == false) {
			throw new Exception("Iteration Setup did not run!");
		}
		return (3840, 6493);
	}

	[Benchmark(Baseline = true)]
	public (uint s1, uint s2) R1M1() {
		Debug.Assert(InitialProgram.Span.SequenceEqual(CurrentProgram));
		uint s1 = Day2.MeasureProgramStepsV1(CurrentProgram);
		Day2.RearrangeProgramForMaxDistV1(ref this.CurrentProgram);
		uint s2 = Day2.MeasureProgramStepsV1(CurrentProgram);
		return (s1, s2);
	}
	[Benchmark()]
	public (uint s1, uint s2) R2M1() {
		Debug.Assert(InitialProgram.Span.SequenceEqual(CurrentProgram));
		uint s1 = Day2.MeasureProgramStepsV1(CurrentProgram);
		Day2.RearrangeProgramForMaxDistV2(ref this.CurrentProgram);
		uint s2 = Day2.MeasureProgramStepsV1(CurrentProgram);
		return (s1, s2);
	}
	[Benchmark()]
	public (uint s1, uint s2) R3M1() {
		Debug.Assert(InitialProgram.Span.SequenceEqual(CurrentProgram));
		uint s1 = Day2.MeasureProgramStepsV1(CurrentProgram);
		Day2.RearrangeProgramForMaxDistV3(ref this.CurrentProgram);
		uint s2 = Day2.MeasureProgramStepsV1(CurrentProgram);
		return (s1, s2);
	}
	[Benchmark()]
	public (uint s1, uint s2) R4M1() {
		Debug.Assert(InitialProgram.Span.SequenceEqual(CurrentProgram));
		uint s1 = Day2.MeasureProgramStepsV1(CurrentProgram);
		Day2.RearrangeProgramForMaxDistV4(ref this.CurrentProgram);
		uint s2 = Day2.MeasureProgramStepsV1(CurrentProgram);
		return (s1, s2);
	}
	[Benchmark()]
	public (uint s1, uint s2) R5M1() {
		Debug.Assert(InitialProgram.Span.SequenceEqual(CurrentProgram));
		uint s1 = Day2.MeasureProgramStepsV1(CurrentProgram);
		Day2.RearrangeProgramForMaxDistV5(ref this.CurrentProgram);
		uint s2 = Day2.MeasureProgramStepsV1(CurrentProgram);
		return (s1, s2);
	}
	[Benchmark()]
	public (uint s1, uint s2) R6M1() {
		Debug.Assert(InitialProgram.Span.SequenceEqual(CurrentProgram));
		uint s1 = Day2.MeasureProgramStepsV1(CurrentProgram);
		Day2.RearrangeProgramForMaxDistV6(ref this.CurrentProgram);
		uint s2 = Day2.MeasureProgramStepsV1(CurrentProgram);
		return (s1, s2);
	}
}
