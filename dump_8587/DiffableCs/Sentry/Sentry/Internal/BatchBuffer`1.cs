namespace Sentry.Internal;

[DebuggerDisplay("Name = {Name}, Capacity = {Capacity}, Additions = {_additions}, AddCount = {AddCount}, IsDisposed = {_disposed}")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class BatchBuffer : IDisposable
{
	[CompilerFeatureRequired("RefStructs")]
	[IsByRefLike]
	[NullableContext(0)]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	public struct FlushScope : IDisposable
	{
		[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
		private BatchBuffer<TItem> _lockObj; //Field offset: 0x0
		private LockScope _scope; //Field offset: 0x0

		internal bool IsEntered
		{
			internal get { } //Length: 11
		}

		[NullableContext(1)]
		internal FlushScope(BatchBuffer<TItem> lockObj, LockScope scope) { }

		public override void Dispose() { }

		[NullableContext(1)]
		internal TItem[] Flush() { }

		internal bool get_IsEntered() { }

	}

	private readonly TItem[] _array; //Field offset: 0x0
	private int _additions; //Field offset: 0x0
	private readonly ScopedCountdownLock _addLock; //Field offset: 0x0
	private readonly Timer _timer; //Field offset: 0x0
	private readonly TimeSpan _timeout; //Field offset: 0x0
	private readonly Action<BatchBuffer`1<TItem>> _timeoutExceededAction; //Field offset: 0x0
	private bool _disposed; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x0

	private int AddCount
	{
		private get { } //Length: 29
	}

	internal int Capacity
	{
		internal get { } //Length: 26
	}

	internal bool IsEmpty
	{
		internal get { } //Length: 8
	}

	internal string Name
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public BatchBuffer`1(int capacity, TimeSpan timeout, Action<BatchBuffer`1<TItem>> timeoutExceededAction, string name = null) { }

	[CompilerGenerated]
	internal static void <ThrowIfLessThanTwo>g__ThrowLessThanTwo|28_0(int value, string paramName) { }

	[CompilerGenerated]
	internal static void <ThrowIfNegativeOrZero>g__ThrowNegativeOrZero|29_0(TimeSpan value, string paramName) { }

	internal BatchBufferAddStatus Add(TItem item) { }

	private void Clear(int length) { }

	private void DisableTimer() { }

	public override void Dispose() { }

	private void EnableTimer() { }

	private void ExitFlushScope() { }

	private int get_AddCount() { }

	internal int get_Capacity() { }

	internal bool get_IsEmpty() { }

	[CompilerGenerated]
	internal string get_Name() { }

	[NullableContext(2)]
	internal void OnIntervalElapsed(object state) { }

	private static void ThrowIfLessThanTwo(int value, string paramName) { }

	private static void ThrowIfNegativeOrZero(TimeSpan value, string paramName) { }

	private TItem[] ToArray(int length) { }

	private TItem[] ToArrayAndClear(int length) { }

	private TItem[] ToArrayAndClear() { }

	[NullableContext(0)]
	internal FlushScope<TItem> TryEnterFlushScope() { }

}

