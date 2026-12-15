namespace DevToDev.Analytics.Platform.Windows;

internal class UserCard : IPlatformUserCard
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Action<Object> onGet; //Field offset: 0x10
		public object value; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <Get>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public Action<Int64> onGet; //Field offset: 0x10
		public long longValue; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <Get>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action<Boolean> onGet; //Field offset: 0x10
		public bool boolValue; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <Get>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public Action<String> onGet; //Field offset: 0x10
		public string stringValue; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <Get>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Action<Int32> onGet; //Field offset: 0x10
		public int intValue; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <Get>b__0() { }

	}

	[CompilerGenerated]
	private struct <Get>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<Object> onGet; //Field offset: 0x28
		public string key; //Field offset: 0x30
		private <>c__DisplayClass3_0 <>8__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Get>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<Int64> onGet; //Field offset: 0x28
		public string key; //Field offset: 0x30
		private <>c__DisplayClass4_0 <>8__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Get>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<Boolean> onGet; //Field offset: 0x28
		public string key; //Field offset: 0x30
		private <>c__DisplayClass5_0 <>8__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Get>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<String> onGet; //Field offset: 0x28
		public string key; //Field offset: 0x30
		private <>c__DisplayClass6_0 <>8__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Get>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public Action<Int32> onGet; //Field offset: 0x28
		public string key; //Field offset: 0x30
		private <>c__DisplayClass7_0 <>8__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	private static UserCard() { }

	public UserCard() { }

	public override void ClearUser() { }

	[AsyncStateMachine(typeof(<Get>d__3))]
	public override void Get(string key, Action<Object> onGet) { }

	[AsyncStateMachine(typeof(<Get>d__4))]
	public void Get(string key, Action<Int64> onGet) { }

	[AsyncStateMachine(typeof(<Get>d__5))]
	public void Get(string key, Action<Boolean> onGet) { }

	[AsyncStateMachine(typeof(<Get>d__6))]
	public void Get(string key, Action<String> onGet) { }

	[AsyncStateMachine(typeof(<Get>d__7))]
	public void Get(string key, Action<Int32> onGet) { }

	public override void Increment(string key, long value) { }

	public override void Increment(string key, double value) { }

	public override void Set(string key, long value) { }

	public override void Set(string key, double value) { }

	public override void Set(string key, string value) { }

	public override void Set(string key, bool value) { }

	public override void SetCheater(bool value) { }

	public override void SetTester(bool value) { }

	public override void Unset(String[] keys) { }

}

