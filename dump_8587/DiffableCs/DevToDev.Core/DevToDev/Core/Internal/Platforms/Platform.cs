namespace DevToDev.Core.Internal.Platforms;

internal sealed class Platform : IPlatform, IReleasable
{
	[CompilerGenerated]
	private struct <GetDisplayInfo>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<DisplayInfo> <>t__builder; //Field offset: 0x8
		public Platform <>4__this; //Field offset: 0x20
		private long <width>5__2; //Field offset: 0x28
		private string <resolution>5__3; //Field offset: 0x30
		private TaskAwaiter<Int64> <>u__1; //Field offset: 0x38
		private DisplayInfo <>7__wrap3; //Field offset: 0x40
		private DisplayInfo <>7__wrap4; //Field offset: 0x48
		private DisplayInfo <>7__wrap5; //Field offset: 0x50
		private TaskAwaiter<Double> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IApplicationProvider applicationProvider; //Field offset: 0x10
	private readonly IDeviceProvider deviceProvider; //Field offset: 0x18
	private readonly IDisplayProvider displayProvider; //Field offset: 0x20
	private readonly ILifecycleProvider lifecycleProvider; //Field offset: 0x28
	private bool initialized; //Field offset: 0x30
	[CompilerGenerated]
	private Action OnApplicationStart; //Field offset: 0x38
	[CompilerGenerated]
	private Action OnApplicationEnterForeground; //Field offset: 0x40
	[CompilerGenerated]
	private Action OnApplicationEnterBackground; //Field offset: 0x48
	[CompilerGenerated]
	private Action OnApplicationStop; //Field offset: 0x50

	public override event Action OnApplicationEnterBackground
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event Action OnApplicationEnterForeground
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event Action OnApplicationStart
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event Action OnApplicationStop
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public Platform(IApplicationProvider applicationProvider, IDeviceProvider deviceProvider, IDisplayProvider displayProvider, ILifecycleProvider lifecycleProvider) { }

	[CompilerGenerated]
	public override void add_OnApplicationEnterBackground(Action value) { }

	[CompilerGenerated]
	public override void add_OnApplicationEnterForeground(Action value) { }

	[CompilerGenerated]
	public override void add_OnApplicationStart(Action value) { }

	[CompilerGenerated]
	public override void add_OnApplicationStop(Action value) { }

	private void ApplicationEnterBackgroundEventHandler() { }

	private void ApplicationEnterForegroundEventHandler() { }

	private void ApplicationStartEventHandler() { }

	private void ApplicationStopEventHandler() { }

	public override void CoppaControlEnable() { }

	public override ApplicationInfo GetApplicationInfo() { }

	public override DeviceInfo GetDeviceInfo() { }

	[AsyncStateMachine(typeof(<GetDisplayInfo>d__22))]
	public override Task<DisplayInfo> GetDisplayInfo() { }

	public override void Initialize() { }

	public override void Release() { }

	[CompilerGenerated]
	public override void remove_OnApplicationEnterBackground(Action value) { }

	[CompilerGenerated]
	public override void remove_OnApplicationEnterForeground(Action value) { }

	[CompilerGenerated]
	public override void remove_OnApplicationStart(Action value) { }

	[CompilerGenerated]
	public override void remove_OnApplicationStop(Action value) { }

	public override bool ValidateReadinessForInitialization() { }

}

