namespace Sentry.Internal;

internal interface IGCImplementation
{

	public long TotalAvailableMemoryBytes
	{
		 get { } //Length: 0
	}

	public void CancelFullGCNotification() { }

	public long get_TotalAvailableMemoryBytes() { }

	public void RegisterForFullGCNotification(int maxGenerationThreshold, int largeObjectHeapThreshold) { }

	public GCNotificationStatus WaitForFullGCComplete(TimeSpan timeout) { }

}

