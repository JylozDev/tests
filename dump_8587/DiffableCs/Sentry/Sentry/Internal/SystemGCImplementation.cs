namespace Sentry.Internal;

internal class SystemGCImplementation : IGCImplementation
{

	public override long TotalAvailableMemoryBytes
	{
		 get { } //Length: 78
	}

	public SystemGCImplementation() { }

	public override void CancelFullGCNotification() { }

	public override long get_TotalAvailableMemoryBytes() { }

	public override void RegisterForFullGCNotification(int maxGenerationThreshold, int largeObjectHeapThreshold) { }

	public override GCNotificationStatus WaitForFullGCComplete(TimeSpan timeout) { }

}

