namespace DevToDev.Core.Internal.Modules.UserCard.Logic;

internal class LogicUserCardModule : ILogicUserCardModule, IUserCardModule
{
	private readonly ILogicAnalyticsModule analyticsLogic; //Field offset: 0x10
	private readonly IPeopleService peopleService; //Field offset: 0x18
	private readonly IProjectService projectService; //Field offset: 0x20

	public override bool IsInitialized
	{
		 get { } //Length: 73
	}

	public override bool IsSessionActive
	{
		 get { } //Length: 73
	}

	public override bool IsTrackingAvailable
	{
		 get { } //Length: 73
	}

	public LogicUserCardModule(ILogicAnalyticsModule analyticsLogic, IPeopleService peopleService, IProjectService projectService) { }

	private void AssertThatLogicIsInitialized() { }

	public override Task ClearUser() { }

	public override Task<Object> Get(string key) { }

	public override bool get_IsInitialized() { }

	public override bool get_IsSessionActive() { }

	public override bool get_IsTrackingAvailable() { }

	public override ExcludeEvents GetExcludeEvents() { }

	public override Task Increment(string key, long value) { }

	public override Task Increment(string key, double value) { }

	private void SendOvercountParams() { }

	public override Task Set(string key, bool value) { }

	public override Task Set(string key, long value) { }

	public override Task Set(string key, double value) { }

	public override Task Set(string key, string value) { }

	public override Task Unset(String[] keys) { }

}

