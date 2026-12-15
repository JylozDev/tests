namespace Sentry.Ben.BlockingDetector;

public class SuppressBlockingDetection : IDisposable
{
	[Nullable(1)]
	internal readonly ITaskBlockingListenerState _listener; //Field offset: 0x10
	[Nullable(2)]
	internal readonly DetectBlockingSynchronizationContext _context; //Field offset: 0x18

	public SuppressBlockingDetection() { }

	[NullableContext(1)]
	internal SuppressBlockingDetection(DetectBlockingSynchronizationContext context, ITaskBlockingListenerState listener) { }

	public override void Dispose() { }

}

