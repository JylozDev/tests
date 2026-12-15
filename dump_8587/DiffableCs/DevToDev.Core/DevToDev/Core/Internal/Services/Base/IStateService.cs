namespace DevToDev.Core.Internal.Services.Base;

internal interface IStateService : IReleasable
{

	public bool IsAnalyticsInitialized
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsAnalyticsInitialized() { }

	public void set_IsAnalyticsInitialized(bool value) { }

}

