namespace Sentry.Ben.BlockingDetector;

internal class StaticTaskBlockingListenerState : ITaskBlockingListenerState
{
	[ThreadStatic]
	private static int SuppressionCount; //Field offset: 0x80000000

	public StaticTaskBlockingListenerState() { }

	public override bool IsSuppressed() { }

	public override void Restore() { }

	public override void Suppress() { }

}

