namespace DevToDev.Core.Internal.Services.Implementations;

internal class ReportService : IReportService, IReleasable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EventEntry, JObject> <>9__17_1; //Field offset: 0x8
		public static Func<UserEntry, Int64> <>9__19_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal JObject <SendBufferedEvents>b__17_1(EventEntry x) { }

		internal long <SendBufferedReports>b__19_0(UserEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		private struct <<SendFlashEvent>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass16_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<BaseReportResult> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<SendFlashEvent>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass16_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ReportService <>4__this; //Field offset: 0x10
		public PackageEntity package; //Field offset: 0x18
		public ProjectEntry activeProject; //Field offset: 0x20
		public Identifiers identifiers; //Field offset: 0x28
		public Func<Task> <>9__1; //Field offset: 0x30

		public <>c__DisplayClass16_0() { }

		[AsyncStateMachine(typeof(<<SendFlashEvent>b__0>d))]
		internal Task <SendFlashEvent>b__0() { }

		[AsyncStateMachine(typeof(<<SendFlashEvent>b__1>d))]
		internal Task <SendFlashEvent>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public UserEntry user; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal bool <SendBufferedEvents>b__0(EventEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public UserEntry user; //Field offset: 0x10
		public ReportService <>4__this; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal bool <SendBufferedReports>b__1(PackageEntry x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		private struct <<SendPackage>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass20_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter<BaseReportResult> <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private struct <<SendPackage>b__1>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass20_0 <>4__this; //Field offset: 0x20
			private TaskAwaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ReportService <>4__this; //Field offset: 0x10
		public PackageEntry package; //Field offset: 0x18
		public ProjectEntry activeProject; //Field offset: 0x20
		public Identifiers identifiers; //Field offset: 0x28
		public UserEntry user; //Field offset: 0x30
		public Func<Task> <>9__1; //Field offset: 0x38
		public Action <>9__2; //Field offset: 0x40

		public <>c__DisplayClass20_0() { }

		[AsyncStateMachine(typeof(<<SendPackage>b__0>d))]
		internal Task <SendPackage>b__0() { }

		[AsyncStateMachine(typeof(<<SendPackage>b__1>d))]
		internal Task <SendPackage>b__1() { }

		internal void <SendPackage>b__2() { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private IEventsController eventsController; //Field offset: 0x18
	private IRepository<UserEntry> userRepository; //Field offset: 0x20
	private IRepository<EventEntry> eventRepository; //Field offset: 0x28
	private IRepository<PackageEntry> packageRepository; //Field offset: 0x30
	private IBackend backend; //Field offset: 0x38
	private IPlatform platform; //Field offset: 0x40
	private ITaskQueue mainTaskQueue; //Field offset: 0x48
	private ITaskQueue networkTaskQueue; //Field offset: 0x50
	private readonly HashSet<Int64> sendingPackageIds; //Field offset: 0x58
	private bool released; //Field offset: 0x60
	[CompilerGenerated]
	private Func<Boolean, Task> OnReportSend; //Field offset: 0x68

	public override event Func<Boolean, Task> OnReportSend
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public ReportService(IStateManager stateManager, IEventsController eventsController, IRepository<UserEntry> userRepository, IRepository<EventEntry> eventRepository, IRepository<PackageEntry> packageRepository, IBackend backend, IPlatform platform, ITaskQueue mainTaskQueue, ITaskQueue networkTaskQueue) { }

	[CompilerGenerated]
	public override void add_OnReportSend(Func<Boolean, Task> value) { }

	private PackageEntity CreatePackage(JObject[] eventJsons) { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnReportSend(Func<Boolean, Task> value) { }

	public override void RemoveAllReports() { }

	public override void SendBufferedEvents() { }

	private void SendBufferedReports() { }

	public override void SendFlashEvent(IEventEntity eventEntity) { }

	private void SendPackage(UserEntry user, PackageEntry package) { }

}

