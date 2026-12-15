namespace DevToDev.Core.Internal.Modules.Analytics.Logic;

internal interface ILogicAnalyticsModule : IAnalyticsModule, IReleasable
{

	public event Func<Task> OnSessionActivated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public bool IsSessionActive
	{
		 get { } //Length: 0
	}

	public bool IsTrackingAvailable
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnSessionActivated(Func<Task> value) { }

	public void Cheater(bool cheater) { }

	public bool get_IsInitialized() { }

	public bool get_IsSessionActive() { }

	public bool get_IsTrackingAvailable() { }

	public ExcludeEvents GetExcludeEvents() { }

	public Task PushOpened(long pushId, string buttonId) { }

	public Task PushReceived(long pushId) { }

	public Task PushToken(bool isAllowed, string token) { }

	[CompilerGenerated]
	public void remove_OnSessionActivated(Func<Task> value) { }

	public void Tester(bool tester) { }

	public void TryGeneratePeopleEvent(bool needFullCard) { }

}

