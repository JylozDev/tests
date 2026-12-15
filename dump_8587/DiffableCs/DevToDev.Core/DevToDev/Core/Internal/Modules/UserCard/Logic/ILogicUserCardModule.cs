namespace DevToDev.Core.Internal.Modules.UserCard.Logic;

internal interface ILogicUserCardModule : IUserCardModule
{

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

	public bool get_IsInitialized() { }

	public bool get_IsSessionActive() { }

	public bool get_IsTrackingAvailable() { }

	public ExcludeEvents GetExcludeEvents() { }

}

