namespace DevToDev.Core.Internal.Backends;

internal interface IHostResolver
{

	public bool HasFallbacks
	{
		 get { } //Length: 0
	}

	public void ClearExhaustion() { }

	public string CurrentHost() { }

	public string CurrentPathPrefix() { }

	public bool get_HasFallbacks() { }

	public bool MarkExhaustionIfNeeded() { }

	public void Reset() { }

	public HostSwitchResult SwitchToNextHost(string failedHost) { }

}

