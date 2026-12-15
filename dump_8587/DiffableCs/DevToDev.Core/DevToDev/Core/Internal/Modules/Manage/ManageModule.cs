namespace DevToDev.Core.Internal.Modules.Manage;

internal class ManageModule : IManageModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String> <>9__9_0; //Field offset: 0x8
		public static Func<String> <>9__11_0; //Field offset: 0x10
		public static Func<String[]> <>9__13_0; //Field offset: 0x18
		public static Func<Byte, String> <>9__15_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal String[] <GetFallbackProxyUrls>b__13_0() { }

		internal string <GetTestCustomUrl>b__11_0() { }

		internal string <GetTestProxyUrl>b__9_0() { }

		internal string <TestString>b__15_1(byte x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public string url; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <SetTestCustomUrl>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public String[] urls; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal void <SetFallbackProxyUrls>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public string value; //Field offset: 0x10
		public ManageModule <>4__this; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <TestString>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public string url; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal void <SetTestProxyUrl>b__0() { }

	}

	[CompilerGenerated]
	private struct <GetFallbackProxyUrls>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String[]> <>t__builder; //Field offset: 0x8
		public ManageModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String[]> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTestCustomUrl>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public ManageModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetTestProxyUrl>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public ManageModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ITaskQueue mainQueue; //Field offset: 0x10

	public override string ExcludeMigrationVersion
	{
		 get { } //Length: 138
		 set { } //Length: 156
	}

	public override string SdkVersion
	{
		 get { } //Length: 138
		 set { } //Length: 156
	}

	public ManageModule(ITaskQueue mainQueue) { }

	[CompilerGenerated]
	private void <TestLogs>b__14_0() { }

	public override string get_ExcludeMigrationVersion() { }

	public override string get_SdkVersion() { }

	[AsyncStateMachine(typeof(<GetFallbackProxyUrls>d__13))]
	public override Task<String[]> GetFallbackProxyUrls() { }

	[AsyncStateMachine(typeof(<GetTestCustomUrl>d__11))]
	public override Task<String> GetTestCustomUrl() { }

	[AsyncStateMachine(typeof(<GetTestProxyUrl>d__9))]
	public override Task<String> GetTestProxyUrl() { }

	public override void set_ExcludeMigrationVersion(string value) { }

	public override void set_SdkVersion(string value) { }

	public override void SetFallbackProxyUrls(String[] urls) { }

	public override void SetTestCustomUrl(string url) { }

	public override void SetTestProxyUrl(string url) { }

	public override void TestLogs() { }

	public override void TestString(string value) { }

}

