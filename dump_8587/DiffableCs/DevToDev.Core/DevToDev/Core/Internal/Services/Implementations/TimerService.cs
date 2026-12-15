namespace DevToDev.Core.Internal.Services.Implementations;

internal class TimerService : ITimerService, IReleasable
{
	[CompilerGenerated]
	private struct <<ActivityTimerTickEventHandler>b__37_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public TimerService <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<AliveTimerTickEventHandler>b__34_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public TimerService <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<CurrencyAccrualTimerTickEventHandler>b__35_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public TimerService <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<RequestTimerTickEventHandler>b__36_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public TimerService <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private ITaskQueue mainTaskQueue; //Field offset: 0x18
	private Timer aliveTimer; //Field offset: 0x20
	private Timer currencyAccrualTimer; //Field offset: 0x28
	private Timer requestTimer; //Field offset: 0x30
	private Timer activityTimer; //Field offset: 0x38
	[CompilerGenerated]
	private Func<Task> OnAliveTimerTick; //Field offset: 0x40
	[CompilerGenerated]
	private Func<Task> OnCurrencyAccrualTimerTick; //Field offset: 0x48
	[CompilerGenerated]
	private Func<Task> OnRequestTimerTick; //Field offset: 0x50
	[CompilerGenerated]
	private Func<Task> OnActivityTimerTick; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsEnable>k__BackingField; //Field offset: 0x60

	public override event Func<Task> OnActivityTimerTick
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<Task> OnAliveTimerTick
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<Task> OnCurrencyAccrualTimerTick
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override event Func<Task> OnRequestTimerTick
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public private override bool IsEnable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TimerService(IStateManager stateManager, ITaskQueue mainTaskQueue) { }

	[AsyncStateMachine(typeof(<<ActivityTimerTickEventHandler>b__37_0>d))]
	[CompilerGenerated]
	private Task <ActivityTimerTickEventHandler>b__37_0() { }

	[AsyncStateMachine(typeof(<<AliveTimerTickEventHandler>b__34_0>d))]
	[CompilerGenerated]
	private Task <AliveTimerTickEventHandler>b__34_0() { }

	[AsyncStateMachine(typeof(<<CurrencyAccrualTimerTickEventHandler>b__35_0>d))]
	[CompilerGenerated]
	private Task <CurrencyAccrualTimerTickEventHandler>b__35_0() { }

	[AsyncStateMachine(typeof(<<RequestTimerTickEventHandler>b__36_0>d))]
	[CompilerGenerated]
	private Task <RequestTimerTickEventHandler>b__36_0() { }

	private void ActivityTimerTickEventHandler(object sender, ElapsedEventArgs args) { }

	[CompilerGenerated]
	public override void add_OnActivityTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnAliveTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnCurrencyAccrualTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public override void add_OnRequestTimerTick(Func<Task> value) { }

	private void AliveTimerTickEventHandler(object sender, ElapsedEventArgs args) { }

	private void AssertThatTimersAreEnable() { }

	private void AssertThatTimersAreNotEnable() { }

	private void CurrencyAccrualTimerTickEventHandler(object sender, ElapsedEventArgs args) { }

	[CompilerGenerated]
	public override bool get_IsEnable() { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnActivityTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnAliveTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnCurrencyAccrualTimerTick(Func<Task> value) { }

	[CompilerGenerated]
	public override void remove_OnRequestTimerTick(Func<Task> value) { }

	private void RequestTimerTickEventHandler(object sender, ElapsedEventArgs args) { }

	public override void ResetActivityTimer() { }

	public override void ResetAliveTimer() { }

	public override void ResetAllTimers() { }

	public override void ResetCurrencyAccrualsTimer() { }

	public override void ResetRequestTimer() { }

	[CompilerGenerated]
	private void set_IsEnable(bool value) { }

	public override void StartAllTimers() { }

	public override void StopAllTimers() { }

	public override void UpdateTimersConfiguration() { }

}

