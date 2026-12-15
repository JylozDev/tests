namespace Core;

[Extension]
public static class SchedulerExtensions
{
	[CompilerGenerated]
	private sealed class <DelayRoutine>d__1 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TimeSpan delay; //Field offset: 0x20
		public IDeferred<Unit> deferred; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <DelayRoutine>d__1(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <WaitWhileRoutine>d__3 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TimeSpan timeout; //Field offset: 0x20
		public Func<Boolean> condition; //Field offset: 0x28
		public IDeferred<Unit> deferred; //Field offset: 0x30
		private float <timeoutTs>5__2; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <WaitWhileRoutine>d__3(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[Extension]
	public static IAwaiter<Unit> Delay(IScheduler scheduler, TimeSpan delay) { }

	[IteratorStateMachine(typeof(<DelayRoutine>d__1))]
	private static IEnumerator DelayRoutine(TimeSpan delay, IDeferred<Unit> deferred) { }

	[Extension]
	public static IAwaiter<Unit> WaitWhile(IScheduler scheduler, Func<Boolean> condition, TimeSpan timeout) { }

	[IteratorStateMachine(typeof(<WaitWhileRoutine>d__3))]
	private static IEnumerator WaitWhileRoutine(Func<Boolean> condition, TimeSpan timeout, IDeferred<Unit> deferred) { }

}

