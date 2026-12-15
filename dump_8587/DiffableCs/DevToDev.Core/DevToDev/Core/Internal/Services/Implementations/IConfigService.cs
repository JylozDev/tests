namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IConfigService : IReleasable
{

	public event Func<RemoteConfigJson, Task> OnConfigUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnIdentifiersUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnOfferNoConnection
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> OnOfferUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Error, Task> OnOfferUserChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnSdkConfigUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnUserCountingTypeChange
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnConfigUpdate(Func<RemoteConfigJson, Task> value) { }

	[CompilerGenerated]
	public void add_OnIdentifiersUpdate(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnOfferNoConnection(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnOfferUpdate(Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> value) { }

	[CompilerGenerated]
	public void add_OnOfferUserChanged(Func<Error, Task> value) { }

	[CompilerGenerated]
	public void add_OnSdkConfigUpdate(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnUserCountingTypeChange(Func<Task> value) { }

	public void ReceiveABBackendOffers() { }

	public void ReceiveABConfig() { }

	public void ReceivingSdkConfig() { }

	public void ReceivingUserBackendIds() { }

	[CompilerGenerated]
	public void remove_OnConfigUpdate(Func<RemoteConfigJson, Task> value) { }

	[CompilerGenerated]
	public void remove_OnIdentifiersUpdate(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnOfferNoConnection(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnOfferUpdate(Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> value) { }

	[CompilerGenerated]
	public void remove_OnOfferUserChanged(Func<Error, Task> value) { }

	[CompilerGenerated]
	public void remove_OnSdkConfigUpdate(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnUserCountingTypeChange(Func<Task> value) { }

}

