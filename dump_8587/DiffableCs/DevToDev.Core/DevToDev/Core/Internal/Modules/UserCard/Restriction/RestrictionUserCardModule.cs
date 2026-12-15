namespace DevToDev.Core.Internal.Modules.UserCard.Restriction;

internal class RestrictionUserCardModule : IRestrictionUserCardModule, IUserCardModule
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public string key; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal bool <ValidatePeopleEventExcluding>b__0(string x) { }

	}

	[CompilerGenerated]
	private struct <ClearUser>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Get>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Object> <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		public string key; //Field offset: 0x28
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Increment>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		public string key; //Field offset: 0x28
		public long value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Increment>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		public string key; //Field offset: 0x28
		public double value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Set>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		public string key; //Field offset: 0x28
		public bool value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Set>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		public string key; //Field offset: 0x28
		public long value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Set>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		public string key; //Field offset: 0x28
		public double value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Set>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		public string key; //Field offset: 0x28
		public string value; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unset>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RestrictionUserCardModule <>4__this; //Field offset: 0x20
		public String[] keys; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ILogicUserCardModule logic; //Field offset: 0x10
	private readonly IValidator validator; //Field offset: 0x18
	private readonly IBounder bounder; //Field offset: 0x20

	public RestrictionUserCardModule(ILogicUserCardModule logic, IValidator validator, IBounder bounder) { }

	[AsyncStateMachine(typeof(<ClearUser>d__12))]
	public override Task ClearUser() { }

	[AsyncStateMachine(typeof(<Get>d__4))]
	public override Task<Object> Get(string key) { }

	[AsyncStateMachine(typeof(<Increment>d__10))]
	public override Task Increment(string key, long value) { }

	[AsyncStateMachine(typeof(<Increment>d__11))]
	public override Task Increment(string key, double value) { }

	private bool IsAllowedKeyToIncrement(string method, string key) { }

	private void NotifyThatMethodExecutionWasCanceled(string method) { }

	[AsyncStateMachine(typeof(<Set>d__5))]
	public override Task Set(string key, bool value) { }

	[AsyncStateMachine(typeof(<Set>d__6))]
	public override Task Set(string key, long value) { }

	[AsyncStateMachine(typeof(<Set>d__7))]
	public override Task Set(string key, double value) { }

	[AsyncStateMachine(typeof(<Set>d__8))]
	public override Task Set(string key, string value) { }

	private string ToLowerIfRestrictedKey(string key) { }

	[AsyncStateMachine(typeof(<Unset>d__9))]
	public override Task Unset(String[] keys) { }

	private bool ValidateInitialization(string method) { }

	private bool ValidatePeopleEventExcluding(string method, string key) { }

	private bool ValidateValueTypeIfRestrictedKey(string method, string key, T value) { }

}

