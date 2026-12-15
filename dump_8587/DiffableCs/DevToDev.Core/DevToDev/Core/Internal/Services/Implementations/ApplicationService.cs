namespace DevToDev.Core.Internal.Services.Implementations;

internal sealed class ApplicationService : IApplicationService, IReleasable
{
	[CompilerGenerated]
	private struct <<ApplicationActivateEventHandler>b__19_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApplicationService <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<ApplicationDeactivateEventHandler>b__20_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ApplicationService <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IStateManager stateManager; //Field offset: 0x10
	private readonly IPlatform platform; //Field offset: 0x18
	private readonly IRepository<ProjectEntry> projectRepository; //Field offset: 0x20
	private readonly ITaskQueue mainTaskQueue; //Field offset: 0x28
	private bool initialized; //Field offset: 0x30
	[CompilerGenerated]
	private Func<Task> OnApplicationActivate; //Field offset: 0x38
	[CompilerGenerated]
	private Func<Task> OnApplicationDeactivate; //Field offset: 0x40

	public override event Func<Task> OnApplicationActivate
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<Task> OnApplicationDeactivate
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override string ApplicationVersion
	{
		 get { } //Length: 178
		 set { } //Length: 239
	}

	public ApplicationService(IStateManager stateManager, IPlatform platform, IRepository<ProjectEntry> projectRepository, ITaskQueue mainTaskQueue) { }

	[AsyncStateMachine(typeof(<<ApplicationActivateEventHandler>b__19_0>d))]
	[CompilerGenerated]
	private Task <ApplicationActivateEventHandler>b__19_0() { }

	[AsyncStateMachine(typeof(<<ApplicationDeactivateEventHandler>b__20_0>d))]
	[CompilerGenerated]
	private Task <ApplicationDeactivateEventHandler>b__20_0() { }

	[CompilerGenerated]
	public override void add_OnApplicationActivate(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnApplicationDeactivate(Func<Task> value) { }

	private void ApplicationActivateEventHandler() { }

	private void ApplicationDeactivateEventHandler() { }

	private void EnsureInitialized() { }

	public override string get_ApplicationVersion() { }

	public override void Initialize() { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnApplicationActivate(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnApplicationDeactivate(Func<Task> value) { }

	public override void set_ApplicationVersion(string value) { }

	public override bool ValidateReadinessForInitialization() { }

}

