namespace DevToDev.Core.Internal.Services.Implementations;

internal class ProjectService : IProjectService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10
		public string orderId; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal bool <IsRealCurrencyPaymentMarked>b__0(RealCurrencyPaymentMarkEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public string appKey; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal bool <Initialize>b__0(ProjectEntry x) { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private IRepository<ProjectEntry> projectRepository; //Field offset: 0x18
	private IRepository<RealCurrencyPaymentMarkEntry> realCurrencyPaymentMarkRepository; //Field offset: 0x20
	private IValidator validator; //Field offset: 0x28
	private IDeviceService deviceService; //Field offset: 0x30

	public override long CountForRequest
	{
		 get { } //Length: 88
	}

	public override bool IsRefererSent
	{
		 get { } //Length: 88
		 set { } //Length: 159
	}

	public override bool IsUserCounting
	{
		 get { } //Length: 88
		 set { } //Length: 159
	}

	public override long SavedTime
	{
		 get { } //Length: 88
		 set { } //Length: 158
	}

	public override long ServerTime
	{
		 get { } //Length: 88
	}

	public override bool TrackingAvailable
	{
		 get { } //Length: 88
		 set { } //Length: 159
	}

	public ProjectService(IStateManager stateManager, IRepository<ProjectEntry> projectRepository, IRepository<RealCurrencyPaymentMarkEntry> realCurrencyPaymentMarkRepository, IValidator validator, IDeviceService deviceService) { }

	public override long get_CountForRequest() { }

	public override bool get_IsRefererSent() { }

	public override bool get_IsUserCounting() { }

	public override long get_SavedTime() { }

	public override long get_ServerTime() { }

	public override bool get_TrackingAvailable() { }

	public override string GetApplicationVersion() { }

	public override ExcludeEvents GetExcludeEvents() { }

	public override long GetNumberOfCurrencies() { }

	public override long GetUserCardKeyCount() { }

	public override void Initialize(string appKey) { }

	private ProjectEntry InstantiateDefaultProject(string applicationKey) { }

	public override bool IsRealCurrencyPaymentMarked(string orderId) { }

	public override void MarkRealCurrencyPayment(string orderId) { }

	private void MigrateExcludes(ProjectEntry project, SdkVersions versions) { }

	public override void Release() { }

	public override void set_IsRefererSent(bool value) { }

	public override void set_IsUserCounting(bool value) { }

	public override void set_SavedTime(long value) { }

	public override void set_TrackingAvailable(bool value) { }

	public override void UpdateValidator() { }

}

