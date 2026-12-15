namespace DevToDev.Core.Internal.Modules.AntiCheat;

internal sealed class AntiCheatModule : IAntiCheatModule
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public AntiCheatModule <>4__this; //Field offset: 0x10
		public string appKey; //Field offset: 0x18
		public string deviceId; //Field offset: 0x20

		public <>c__DisplayClass4_0() { }

		internal bool <VerifyReceipt>b__0() { }

	}

	[CompilerGenerated]
	private struct <VerifyReceipt>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<VerifyResponse> <>t__builder; //Field offset: 0x8
		public AntiCheatModule <>4__this; //Field offset: 0x20
		public string receipt; //Field offset: 0x28
		private <>c__DisplayClass4_0 <>8__1; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x38
		private ConfiguredTaskAwaiter<BaseCertificateResponse> <>u__2; //Field offset: 0x48
		private ConfiguredTaskAwaiter<BaseReceiptValidationResponse> <>u__3; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IStateManager stateManager; //Field offset: 0x10
	private readonly ITaskQueue mainTaskQueue; //Field offset: 0x18
	private readonly IBackend backend; //Field offset: 0x20

	public AntiCheatModule(IStateManager stateManager, ITaskQueue mainTaskQueue, IBackend backend) { }

	[AsyncStateMachine(typeof(<VerifyReceipt>d__4))]
	public override Task<VerifyResponse> VerifyReceipt(string receipt) { }

}

