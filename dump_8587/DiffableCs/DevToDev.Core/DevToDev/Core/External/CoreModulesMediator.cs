namespace DevToDev.Core.External;

internal static class CoreModulesMediator
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Task> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal Task <Deinitialize>b__22_0() { }

	}

	[CompilerGenerated]
	private struct <Deinitialize>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		private ITaskQueue <queue>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static IAnalyticsModule analytics; //Field offset: 0x0
	private static IABTestsModule abTests; //Field offset: 0x8
	private static IUserCardModule userCard; //Field offset: 0x10
	private static ILoggingModule logging; //Field offset: 0x18
	private static IManageModule manage; //Field offset: 0x20
	private static IAntiCheatModule antiCheat; //Field offset: 0x28
	private static IRemoteConfigStorage remoteConfigStorage; //Field offset: 0x30
	private static bool isCoppaControlEnabled; //Field offset: 0x38

	public static IABTestsModule ABTests
	{
		 get { } //Length: 196
	}

	public static IAnalyticsModule Analytics
	{
		 get { } //Length: 189
	}

	public static IAntiCheatModule AntiCheat
	{
		 get { } //Length: 196
	}

	public static ILoggingModule Logging
	{
		 get { } //Length: 196
	}

	public static IManageModule Manage
	{
		 get { } //Length: 196
	}

	public static IRemoteConfigStorage RemoteConfigStorage
	{
		 get { } //Length: 196
	}

	public static IUserCardModule UserCard
	{
		 get { } //Length: 196
	}

	[AsyncStateMachine(typeof(<Deinitialize>d__22))]
	public static void Deinitialize() { }

	public static IABTestsModule get_ABTests() { }

	public static IAnalyticsModule get_Analytics() { }

	public static IAntiCheatModule get_AntiCheat() { }

	public static ILoggingModule get_Logging() { }

	public static IManageModule get_Manage() { }

	public static IRemoteConfigStorage get_RemoteConfigStorage() { }

	public static IUserCardModule get_UserCard() { }

}

