namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IProjectService : IReleasable
{

	public long CountForRequest
	{
		 get { } //Length: 0
	}

	public bool IsRefererSent
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsUserCounting
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long SavedTime
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long ServerTime
	{
		 get { } //Length: 0
	}

	public bool TrackingAvailable
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long get_CountForRequest() { }

	public bool get_IsRefererSent() { }

	public bool get_IsUserCounting() { }

	public long get_SavedTime() { }

	public long get_ServerTime() { }

	public bool get_TrackingAvailable() { }

	public string GetApplicationVersion() { }

	public ExcludeEvents GetExcludeEvents() { }

	public long GetNumberOfCurrencies() { }

	public long GetUserCardKeyCount() { }

	public void Initialize(string appKey) { }

	public bool IsRealCurrencyPaymentMarked(string orderId) { }

	public void MarkRealCurrencyPayment(string orderId) { }

	public void set_IsRefererSent(bool value) { }

	public void set_IsUserCounting(bool value) { }

	public void set_SavedTime(long value) { }

	public void set_TrackingAvailable(bool value) { }

	public void UpdateValidator() { }

}

