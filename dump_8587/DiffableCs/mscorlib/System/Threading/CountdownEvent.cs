namespace System.Threading;

[DebuggerDisplay("Initial Count={InitialCount}, Current Count={CurrentCount}")]
public class CountdownEvent : IDisposable
{
	private int _initialCount; //Field offset: 0x10
	private int _currentCount; //Field offset: 0x14
	private ManualResetEventSlim _event; //Field offset: 0x18
	private bool _disposed; //Field offset: 0x20

	public int CurrentCount
	{
		 get { } //Length: 29
	}

	public bool IsSet
	{
		 get { } //Length: 25
	}

	public CountdownEvent(int initialCount) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	public int get_CurrentCount() { }

	public bool get_IsSet() { }

	public void Reset() { }

	public void Reset(int count) { }

	public bool Signal() { }

	private void ThrowIfDisposed() { }

	public bool TryAddCount(int signalCount) { }

	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

}

