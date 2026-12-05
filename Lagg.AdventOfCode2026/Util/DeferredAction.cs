using System;
using System.Collections.Generic;
using System.Text;

namespace Lagg.AdventOfCode2026;

public struct DeferredAction : IDisposable {
	private bool HasRun;
	public readonly Action Action;
	public DeferredAction(Action action) {
		this.Action = action;
		this.HasRun = false;
	}

	public void Dispose() {
		if (this.HasRun) return;
		this.Action.Invoke();
		this.HasRun = true;
	}

	public static implicit operator DeferredAction(Action action) => new(action);
}
