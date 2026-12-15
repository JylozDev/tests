namespace Sentry.Ben.BlockingDetector;

internal interface ITaskBlockingListenerState
{

	public bool IsSuppressed() { }

	public void Restore() { }

	public void Suppress() { }

}

