namespace DevToDev.Analytics.UnityWrapper.Windows;

internal static class DTDUserCard
{
	[CompilerGenerated]
	private struct <Get>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Object> <>t__builder; //Field offset: 0x8
		public string key; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	private static DTDUserCard() { }

	public static void ClearUser() { }

	[AsyncStateMachine(typeof(<Get>d__3))]
	public static Task<Object> Get(string key) { }

	public static void Increment(string key, long value) { }

	public static void Increment(string key, double value) { }

	public static void Set(string key, bool value) { }

	public static void Set(string key, long value) { }

	public static void Set(string key, double value) { }

	public static void Set(string key, string value) { }

	public static void SetCheater(bool value) { }

	public static void SetTester(bool value) { }

	public static void Unset(String[] keys) { }

}

