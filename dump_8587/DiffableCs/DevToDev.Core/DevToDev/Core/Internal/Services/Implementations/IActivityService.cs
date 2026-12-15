namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IActivityService : IReleasable
{

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public long SessionId
	{
		 get { } //Length: 0
	}

	public bool get_IsActive() { }

	public long get_SessionId() { }

	public long GetSessionIdOfUser(long userId) { }

	public bool StartActivity() { }

	public long StopActivity() { }

	public void UpdateLastForegroundCheckTime() { }

}

