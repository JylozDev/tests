namespace DevToDev.Core.Internal.Services.Implementations;

internal sealed class ActivityService : IActivityService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public long userId; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <GetSessionIdOfUser>b__0(UserEntry x) { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private IRepository<UserEntry> userRepository; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x20

	public private override bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override long SessionId
	{
		 get { } //Length: 88
	}

	public ActivityService(IStateManager stateManager, IRepository<UserEntry> userRepository) { }

	[CompilerGenerated]
	public override bool get_IsActive() { }

	public override long get_SessionId() { }

	public override long GetSessionIdOfUser(long userId) { }

	public override void Release() { }

	[CompilerGenerated]
	private void set_IsActive(bool value) { }

	public override bool StartActivity() { }

	public override long StopActivity() { }

	public override void UpdateLastForegroundCheckTime() { }

}

