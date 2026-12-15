namespace DevToDev.Core.Internal.Services.Implementations;

internal class UserService : IUserService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UserEntry, Boolean> <>9__37_0; //Field offset: 0x8
		public static Func<UserEntry, Boolean> <>9__39_0; //Field offset: 0x10
		public static Func<UserEntry, Boolean> <>9__45_0; //Field offset: 0x18
		public static Func<UserEntry, Int32> <>9__48_0; //Field offset: 0x20
		public static Func<UserEntry, String> <>9__51_0; //Field offset: 0x28
		public static Func<UserEntry, Int64> <>9__53_0; //Field offset: 0x30
		public static Func<UserEntry, String> <>9__66_1; //Field offset: 0x38
		public static Func<UserEntry, Int64> <>9__66_2; //Field offset: 0x40
		public static Func<UserEntry, String> <>9__71_1; //Field offset: 0x48
		public static Func<UserEntry, Int32> <>9__71_2; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal long <get_ActiveUserDevToDevId>b__53_0(UserEntry activeUser) { }

		internal string <get_ActiveUserId>b__51_0(UserEntry activeUser) { }

		internal bool <get_HasDevToDevIds>b__45_0(UserEntry activeUser) { }

		internal bool <get_IsDefaultUser>b__37_0(UserEntry activeUser) { }

		internal bool <get_IsLevelResourcesSuspended>b__39_0(UserEntry activeUser) { }

		internal int <GetUserLevel>b__48_0(UserEntry activeUser) { }

		internal string <GetUsersData>b__71_1(UserEntry x) { }

		internal int <GetUsersData>b__71_2(UserEntry x) { }

		internal string <RemoveInactiveUsers>b__66_1(UserEntry x) { }

		internal long <RemoveInactiveUsers>b__66_2(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10

		public <>c__DisplayClass33_0() { }

		internal bool <Initialize>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public bool value; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal void <set_IsLevelResourcesSuspended>b__0(UserEntry activeUser) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		public int level; //Field offset: 0x10

		public <>c__DisplayClass49_0() { }

		internal void <SetUserLevel>b__0(UserEntry activeUser) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10
		public string fromUserId; //Field offset: 0x18

		public <>c__DisplayClass59_0() { }

		internal bool <ReplaceUserId>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10
		public string userId; //Field offset: 0x18

		public <>c__DisplayClass60_0() { }

		internal bool <ActivateUser>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10
		public string userId; //Field offset: 0x18

		public <>c__DisplayClass62_0() { }

		internal bool <Contains>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass63_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10

		public <>c__DisplayClass63_0() { }

		internal bool <ContainsDefaultUser>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass64_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10
		public string userId; //Field offset: 0x18

		public <>c__DisplayClass64_0() { }

		internal bool <RemoveUser>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass65_0
	{
		public UserEntry userEntry; //Field offset: 0x10

		public <>c__DisplayClass65_0() { }

		internal bool <RemoveUser>b__0(UserParametersInfoEntry x) { }

		internal bool <RemoveUser>b__1(UserParameterEntry x) { }

		internal bool <RemoveUser>b__2(EventEntry x) { }

		internal bool <RemoveUser>b__3(PackageEntry x) { }

		internal bool <RemoveUser>b__4(LevelResourceEntry x) { }

		internal bool <RemoveUser>b__5(CurrencyAccrualInfoEntry x) { }

		internal bool <RemoveUser>b__6(CurrencyAccrualEntry x) { }

		internal bool <RemoveUser>b__7(TutorialStepMarkEntry x) { }

		internal bool <RemoveUser>b__8(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass66_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10
		public UserEntry activeUser; //Field offset: 0x18

		public <>c__DisplayClass66_0() { }

		internal bool <RemoveInactiveUsers>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass67_0
	{
		public UserEntry activeUser; //Field offset: 0x10
		public long step; //Field offset: 0x18

		public <>c__DisplayClass67_0() { }

		internal bool <IsTutorialStepMarked>b__0(TutorialStepMarkEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass70_0
	{
		public long userId; //Field offset: 0x10

		public <>c__DisplayClass70_0() { }

		internal bool <GetLevelOfUser>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass71_0
	{
		public ProjectEntry activeProject; //Field offset: 0x10

		public <>c__DisplayClass71_0() { }

		internal bool <GetUsersData>b__0(UserEntry x) { }

	}

	[CompilerGenerated]
	private struct <ActivateUser>d__60 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string userId; //Field offset: 0x20
		public UserService <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RemoveInactiveUsers>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public UserService <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetUserLevel>d__49 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int level; //Field offset: 0x20
		public UserService <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private IRepository<ProjectEntry> projectRepository; //Field offset: 0x18
	private IRepository<UserEntry> userRepository; //Field offset: 0x20
	private IRepository<TutorialStepMarkEntry> tutorialStepMarkRepository; //Field offset: 0x28
	private IRepository<CurrencyAccrualInfoEntry> currencyAccrualsInfoRepository; //Field offset: 0x30
	private IRepository<CurrencyAccrualEntry> currencyAccrualRepository; //Field offset: 0x38
	private IRepository<EventEntry> eventRepository; //Field offset: 0x40
	private IRepository<LevelResourceEntry> levelResourceRepository; //Field offset: 0x48
	private IRepository<PackageEntry> packageRepository; //Field offset: 0x50
	private IRepository<UserParameterEntry> userParameterRepository; //Field offset: 0x58
	private IRepository<UserParametersInfoEntry> userParametersInfoRepository; //Field offset: 0x60
	private LocationEntity locationEntity; //Field offset: 0x68
	[CompilerGenerated]
	private Action OnIdentifiersErased; //Field offset: 0x70
	[CompilerGenerated]
	private Func<Task> OnLevelChanged; //Field offset: 0x78
	[CompilerGenerated]
	private Func<UserEntry, Task> OnUserChanged; //Field offset: 0x80
	[CompilerGenerated]
	private Func<Int64[], Task> OnUserDeleted; //Field offset: 0x88
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private bool <AlwaysNeedBackendIdsRequest>k__BackingField; //Field offset: 0x91

	public override event Action OnIdentifiersErased
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event Func<Task> OnLevelChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<UserEntry, Task> OnUserChanged
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override event Func<Int64[], Task> OnUserDeleted
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override long ActiveUserDevToDevId
	{
		 get { } //Length: 279
	}

	public override string ActiveUserId
	{
		 get { } //Length: 279
	}

	public override bool AlwaysNeedBackendIdsRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public override bool HasDevToDevIds
	{
		 get { } //Length: 279
	}

	public override bool IsBalanceSent
	{
		 get { } //Length: 165
		 set { } //Length: 177
	}

	public override bool IsDefaultUser
	{
		 get { } //Length: 279
	}

	public private override bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public override bool IsLevelResourcesSuspended
	{
		 get { } //Length: 279
		 set { } //Length: 176
	}

	public override bool IsUserActive
	{
		 get { } //Length: 73
	}

	public override bool NeedResetDevToDevIds
	{
		 get { } //Length: 313
	}

	public UserService(IStateManager stateManager, IRepository<ProjectEntry> projectRepository, IRepository<UserEntry> userRepository, IRepository<TutorialStepMarkEntry> tutorialStepMarkRepository, IRepository<CurrencyAccrualInfoEntry> currencyAccrualsInfoRepository, IRepository<CurrencyAccrualEntry> currencyAccrualRepository, IRepository<EventEntry> eventRepository, IRepository<LevelResourceEntry> levelResourceRepository, IRepository<PackageEntry> packageRepository, IRepository<UserParameterEntry> userParameterRepository, IRepository<UserParametersInfoEntry> userParametersInfoRepository) { }

	public override void ActivateLocation(string name, Nullable<Int32> difficulty, string source) { }

	[AsyncStateMachine(typeof(<ActivateUser>d__60))]
	public override Task ActivateUser(string userId) { }

	[CompilerGenerated]
	public override void add_OnIdentifiersErased(Action value) { }

	[CompilerGenerated]
	public override void add_OnLevelChanged(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnUserChanged(Func<UserEntry, Task> value) { }

	[CompilerGenerated]
	public override void add_OnUserDeleted(Func<Int64[], Task> value) { }

	public override void ChangeUserId(string userId, bool dropDefault) { }

	public override void ClearLocation(bool writeLog) { }

	public override bool Contains(string userId) { }

	public bool ContainsDefaultUser() { }

	public override void CreateUser(string userId, bool isDefault = true) { }

	public override void DropBackendIdsForAllUsers() { }

	private void EnsureInitialized() { }

	public override long get_ActiveUserDevToDevId() { }

	public override string get_ActiveUserId() { }

	[CompilerGenerated]
	public override bool get_AlwaysNeedBackendIdsRequest() { }

	public override bool get_HasDevToDevIds() { }

	public override bool get_IsBalanceSent() { }

	public override bool get_IsDefaultUser() { }

	[CompilerGenerated]
	public override bool get_IsInitialized() { }

	public override bool get_IsLevelResourcesSuspended() { }

	public override bool get_IsUserActive() { }

	public override bool get_NeedResetDevToDevIds() { }

	public override int GetLevelOfUser(long userId) { }

	public override LocationEntity GetLocation() { }

	public override int GetUserLevel() { }

	public override IDictionary<String, Int32> GetUsersData() { }

	public override void Initialize() { }

	public override bool IsTutorialStepMarked(long step) { }

	public override void MarkTutorialStep(long step) { }

	private T ReceiveActiveUserProperty(Func<UserEntry, T> getter) { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnIdentifiersErased(Action value) { }

	[CompilerGenerated]
	public override void remove_OnLevelChanged(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnUserChanged(Func<UserEntry, Task> value) { }

	[CompilerGenerated]
	public override void remove_OnUserDeleted(Func<Int64[], Task> value) { }

	[AsyncStateMachine(typeof(<RemoveInactiveUsers>d__66))]
	public override Task RemoveInactiveUsers() { }

	public override void RemoveUser(string userId) { }

	private void RemoveUser(UserEntry userEntry) { }

	public override void ReplaceUserId(string fromUserId, string toUserId) { }

	public override void ResetUserToDefault() { }

	[CompilerGenerated]
	public override void set_AlwaysNeedBackendIdsRequest(bool value) { }

	public override void set_IsBalanceSent(bool value) { }

	[CompilerGenerated]
	private void set_IsInitialized(bool value) { }

	public override void set_IsLevelResourcesSuspended(bool value) { }

	[AsyncStateMachine(typeof(<SetUserLevel>d__49))]
	public override Task SetUserLevel(int level) { }

	private void UpdateActiveUser(Action<UserEntry> updater) { }

}

