namespace Sentry.Ben.BlockingDetector;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DetectBlockingSynchronizationContext : SynchronizationContext
{
	private readonly IBlockingMonitor _monitor; //Field offset: 0x18
	[Nullable(2)]
	private readonly SynchronizationContext _syncCtx; //Field offset: 0x20
	internal int _isSuppressed; //Field offset: 0x28

	public DetectBlockingSynchronizationContext(IBlockingMonitor monitor) { }

	public DetectBlockingSynchronizationContext(IBlockingMonitor monitor, SynchronizationContext syncCtx) { }

	internal void Restore() { }

	internal void Suppress() { }

	public virtual int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout) { }

	private int WaitInternal(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout) { }

}

