namespace DevToDev.Core.Internal.Services.Implementations;

internal sealed class ConfigsService : IConfigService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int64, ABTestsSuitableExperiment> <>9__44_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ABTestsSuitableExperiment <ReceiveABBackendOffers>b__44_0(long x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		private struct <<ReceivingSdkConfig>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass37_0 <>4__this; //Field offset: 0x20
			private <>c__DisplayClass37_1 <>8__1; //Field offset: 0x28
			private TaskAwaiter<BaseConfig> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ConfigsService <>4__this; //Field offset: 0x10
		public ProjectEntry activeProject; //Field offset: 0x18
		public Identifiers identifiers; //Field offset: 0x20
		public Versions version; //Field offset: 0x28
		public int previousRepeatDelay; //Field offset: 0x30

		public <>c__DisplayClass37_0() { }

		[AsyncStateMachine(typeof(<<ReceivingSdkConfig>b__0>d))]
		internal Task <ReceivingSdkConfig>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_1
	{
		private struct <<ReceivingSdkConfig>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass37_1 <>4__this; //Field offset: 0x20
			private bool <userCountingTypeChanged>5__2; //Field offset: 0x28
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ResultConfig resultConfig; //Field offset: 0x10
		public <>c__DisplayClass37_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass37_1() { }

		[AsyncStateMachine(typeof(<<ReceivingSdkConfig>b__1>d))]
		internal Task <ReceivingSdkConfig>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_2
	{
		public int newDelay; //Field offset: 0x10
		public <>c__DisplayClass37_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass37_2() { }

		internal void <ReceivingSdkConfig>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		private struct <<TryRequestUserBackendIds>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass39_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<BaseResponse> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ConfigsService <>4__this; //Field offset: 0x10
		public string applicationId; //Field offset: 0x18
		public int attempt; //Field offset: 0x20
		public Identifiers identifiers; //Field offset: 0x28
		public string guid; //Field offset: 0x30
		public long userId; //Field offset: 0x38
		public Action <>9__1; //Field offset: 0x40

		public <>c__DisplayClass39_0() { }

		[AsyncStateMachine(typeof(<<TryRequestUserBackendIds>b__0>d))]
		internal Task <TryRequestUserBackendIds>b__0() { }

		internal void <TryRequestUserBackendIds>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		private struct <<UpdateIdentifiers>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass41_0 <>4__this; //Field offset: 0x20
			private UserEntry <activeUser>5__2; //Field offset: 0x28
			private UserDataJson <json>5__3; //Field offset: 0x30
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ConfigsService <>4__this; //Field offset: 0x10
		public string guid; //Field offset: 0x18
		public long userId; //Field offset: 0x20
		public SuccessResponse<UserDataJson> userDataResponse; //Field offset: 0x28

		public <>c__DisplayClass41_0() { }

		[AsyncStateMachine(typeof(<<UpdateIdentifiers>b__0>d))]
		internal Task <UpdateIdentifiers>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		private struct <<ReceiveABConfig>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass43_0 <>4__this; //Field offset: 0x20
			private <>c__DisplayClass43_1 <>8__1; //Field offset: 0x28
			private ConfiguredTaskAwaiter<BaseResponse> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ConfigsService <>4__this; //Field offset: 0x10
		public ProjectEntry activeProject; //Field offset: 0x18
		public Identifiers identifiers; //Field offset: 0x20
		public Versions version; //Field offset: 0x28
		public BackendUserCard userCard; //Field offset: 0x30
		public UserEntry activeUser; //Field offset: 0x38

		public <>c__DisplayClass43_0() { }

		[AsyncStateMachine(typeof(<<ReceiveABConfig>b__0>d))]
		internal Task <ReceiveABConfig>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_1
	{
		private struct <<ReceiveABConfig>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass43_1 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public BaseResponse response; //Field offset: 0x10
		public <>c__DisplayClass43_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass43_1() { }

		[AsyncStateMachine(typeof(<<ReceiveABConfig>b__1>d))]
		internal Task <ReceiveABConfig>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		private struct <<ReceiveABBackendOffers>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass44_0 <>4__this; //Field offset: 0x20
			private <>c__DisplayClass44_1 <>8__1; //Field offset: 0x28
			private TaskAwaiter<BaseResponse> <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<ReceiveABBackendOffers>b__3>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass44_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ConfigsService <>4__this; //Field offset: 0x10
		public ProjectEntry activeProject; //Field offset: 0x18
		public Identifiers identifiers; //Field offset: 0x20
		public ABTestsSuitableExperiment[] suitableExperiments; //Field offset: 0x28
		public UserEntry activeUser; //Field offset: 0x30
		public Func<Task> <>9__3; //Field offset: 0x38

		public <>c__DisplayClass44_0() { }

		[AsyncStateMachine(typeof(<<ReceiveABBackendOffers>b__1>d))]
		internal Task <ReceiveABBackendOffers>b__1() { }

		[AsyncStateMachine(typeof(<<ReceiveABBackendOffers>b__3>d))]
		internal Task <ReceiveABBackendOffers>b__3() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_1
	{
		private struct <<ReceiveABBackendOffers>b__2>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass44_1 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public BaseResponse response; //Field offset: 0x10
		public <>c__DisplayClass44_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass44_1() { }

		[AsyncStateMachine(typeof(<<ReceiveABBackendOffers>b__2>d))]
		internal Task <ReceiveABBackendOffers>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		private struct <<RunWithDelay>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass45_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public int milliseconds; //Field offset: 0x10
		public Action action; //Field offset: 0x18

		public <>c__DisplayClass45_0() { }

		[AsyncStateMachine(typeof(<<RunWithDelay>b__0>d))]
		internal Task <RunWithDelay>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass46_0
	{
		private struct <<RunInMainTaskQueueWithDelay>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass46_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public int milliseconds; //Field offset: 0x10
		public ConfigsService <>4__this; //Field offset: 0x18
		public Action action; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass46_0() { }

		[AsyncStateMachine(typeof(<<RunInMainTaskQueueWithDelay>b__0>d))]
		internal Task <RunInMainTaskQueueWithDelay>b__0() { }

		internal void <RunInMainTaskQueueWithDelay>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		private struct <<RunInMainTaskQueueWithDelay>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass47_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<RunInMainTaskQueueWithDelay>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass47_0 <>4__this; //Field offset: 0x20
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public int milliseconds; //Field offset: 0x10
		public ConfigsService <>4__this; //Field offset: 0x18
		public Func<Task> action; //Field offset: 0x20
		public Func<Task> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass47_0() { }

		[AsyncStateMachine(typeof(<<RunInMainTaskQueueWithDelay>b__0>d))]
		internal Task <RunInMainTaskQueueWithDelay>b__0() { }

		[AsyncStateMachine(typeof(<<RunInMainTaskQueueWithDelay>b__1>d))]
		internal Task <RunInMainTaskQueueWithDelay>b__1() { }

	}

	[CompilerGenerated]
	private struct <ApplyBackendIdentifiers>d__42 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ConfigsService <>4__this; //Field offset: 0x20
		public UserDataJson userData; //Field offset: 0x28
		public Identifiers identifiers; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int SDK_CONFIG_RECEIVING_REPEAT_PROGRESSION_DELAY = 60000; //Field offset: 0x0
	private IStateManager stateManager; //Field offset: 0x10
	private IABTestsManager abTestsManager; //Field offset: 0x18
	private IRepository<ProjectEntry> projectRepository; //Field offset: 0x20
	private IRepository<UserEntry> userRepository; //Field offset: 0x28
	private IBackend backend; //Field offset: 0x30
	private ITaskQueue mainTaskQueue; //Field offset: 0x38
	private ITaskQueue networkTaskQueue; //Field offset: 0x40
	private IValidator validator; //Field offset: 0x48
	private bool released; //Field offset: 0x50
	private bool sdkConfigReceiving; //Field offset: 0x51
	private string userIdsReceivingOperationGuid; //Field offset: 0x58
	private bool abRemoteConfigRequestInProcess; //Field offset: 0x60
	[CompilerGenerated]
	private Func<Task> OnSdkConfigUpdate; //Field offset: 0x68
	[CompilerGenerated]
	private Func<Task> OnUserCountingTypeChange; //Field offset: 0x70
	[CompilerGenerated]
	private Func<Task> OnIdentifiersUpdate; //Field offset: 0x78
	[CompilerGenerated]
	private Func<RemoteConfigJson, Task> OnConfigUpdate; //Field offset: 0x80
	[CompilerGenerated]
	private Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> OnOfferUpdate; //Field offset: 0x88
	[CompilerGenerated]
	private Func<Task> OnOfferNoConnection; //Field offset: 0x90
	[CompilerGenerated]
	private Func<Error, Task> OnOfferUserChanged; //Field offset: 0x98

	public override event Func<RemoteConfigJson, Task> OnConfigUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override event Func<Task> OnIdentifiersUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<Task> OnOfferNoConnection
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override event Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> OnOfferUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override event Func<Error, Task> OnOfferUserChanged
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public override event Func<Task> OnSdkConfigUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<Task> OnUserCountingTypeChange
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ConfigsService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ProjectEntry> projectRepository, IRepository<UserEntry> userRepository, IBackend backend, ITaskQueue mainTaskQueue, ITaskQueue networkTaskQueue, IValidator validator) { }

	[CompilerGenerated]
	public override void add_OnConfigUpdate(Func<RemoteConfigJson, Task> value) { }

	[CompilerGenerated]
	public override void add_OnIdentifiersUpdate(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnOfferNoConnection(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnOfferUpdate(Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> value) { }

	[CompilerGenerated]
	public override void add_OnOfferUserChanged(Func<Error, Task> value) { }

	[CompilerGenerated]
	public override void add_OnSdkConfigUpdate(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnUserCountingTypeChange(Func<Task> value) { }

	[AsyncStateMachine(typeof(<ApplyBackendIdentifiers>d__42))]
	private Task ApplyBackendIdentifiers(Identifiers identifiers, UserDataJson userData) { }

	public override void ReceiveABBackendOffers() { }

	public override void ReceiveABConfig() { }

	public override void ReceivingSdkConfig() { }

	private void ReceivingSdkConfig(int previousRepeatDelay) { }

	public override void ReceivingUserBackendIds() { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnConfigUpdate(Func<RemoteConfigJson, Task> value) { }

	[CompilerGenerated]
	public override void remove_OnIdentifiersUpdate(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnOfferNoConnection(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnOfferUpdate(Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> value) { }

	[CompilerGenerated]
	public override void remove_OnOfferUserChanged(Func<Error, Task> value) { }

	[CompilerGenerated]
	public override void remove_OnSdkConfigUpdate(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnUserCountingTypeChange(Func<Task> value) { }

	private void RunInMainTaskQueueWithDelay(int milliseconds, Func<Task> action) { }

	private void RunInMainTaskQueueWithDelay(int milliseconds, Action action) { }

	private void RunWithDelay(int milliseconds, Action action) { }

	private void TryRequestUserBackendIds(string applicationId, long userId, Identifiers identifiers, int attempt, string guid) { }

	private void UpdateIdentifiers(long userId, string guid, SuccessResponse<UserDataJson> userDataResponse) { }

	private void UpdateIdentifiersManually(long userId, string guid, ErrorResponse response) { }

	private bool ValidateTrackingForABTests() { }

}

