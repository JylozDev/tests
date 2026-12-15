namespace Sentry.Threading;

[DebuggerDisplay("IsSet = {IsSet}, Count = {Count}, IsEngaged = {IsEngaged}")]
internal sealed class ScopedCountdownLock : IDisposable
{
	[CompilerFeatureRequired("RefStructs")]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	public struct CounterScope : IDisposable
	{
		[Nullable(2)]
		private ScopedCountdownLock _lockObj; //Field offset: 0x0

		internal bool IsEntered
		{
			internal get { } //Length: 8
		}

		[NullableContext(1)]
		internal CounterScope(ScopedCountdownLock lockObj) { }

		public override void Dispose() { }

		internal bool get_IsEntered() { }

	}

	[CompilerFeatureRequired("RefStructs")]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	public struct LockScope : IDisposable
	{
		[Nullable(2)]
		private ScopedCountdownLock _lockObj; //Field offset: 0x0

		internal bool IsEntered
		{
			internal get { } //Length: 8
		}

		[NullableContext(1)]
		internal LockScope(ScopedCountdownLock lockObj) { }

		public override void Dispose() { }

		internal bool get_IsEntered() { }

		internal void Wait() { }

	}

	[Nullable(1)]
	private readonly CountdownEvent _event; //Field offset: 0x10
	private InterlockedBoolean _isEngaged; //Field offset: 0x18

	internal int Count
	{
		internal get { } //Length: 59
	}

	internal bool IsEngaged
	{
		internal get { } //Length: 25
	}

	internal bool IsSet
	{
		internal get { } //Length: 29
	}

	internal ScopedCountdownLock() { }

	public override void Dispose() { }

	private void ExitCounterScope() { }

	private void ExitLockScope() { }

	internal int get_Count() { }

	internal bool get_IsEngaged() { }

	internal bool get_IsSet() { }

	internal CounterScope TryEnterCounterScope() { }

	internal LockScope TryEnterLockScope() { }

}

