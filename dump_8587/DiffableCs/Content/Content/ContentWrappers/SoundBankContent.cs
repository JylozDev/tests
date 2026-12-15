namespace Content.ContentWrappers;

public class SoundBankContent : ILoadedContent, ISoundBankContent
{
	[CompilerGenerated]
	private struct <Load>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SoundBankContent <>4__this; //Field offset: 0x20
		private WwiseAddressableSoundBank <bank>5__2; //Field offset: 0x28
		private float <timeoutTime>5__3; //Field offset: 0x30
		private YieldAwaiter <>u__1; //Field offset: 0x34

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unload>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SoundBankContent <>4__this; //Field offset: 0x20
		private WwiseAddressableSoundBank <bank>5__2; //Field offset: 0x28
		private float <timeoutTime>5__3; //Field offset: 0x30
		private YieldAwaiter <>u__1; //Field offset: 0x34

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _timeoutSeconds = 30; //Field offset: 0x0
	private readonly Bank _bank; //Field offset: 0x10
	private BankLoadState _state; //Field offset: 0x18

	public override bool IsLoaded
	{
		 get { } //Length: 8
	}

	public string LoadedLanguage
	{
		 get { } //Length: 52
	}

	public override float PercentComplete
	{
		 get { } //Length: 9
	}

	public SoundBankContent(Bank bank) { }

	public override bool get_IsLoaded() { }

	public string get_LoadedLanguage() { }

	public override float get_PercentComplete() { }

	[AsyncStateMachine(typeof(<Load>d__10))]
	public override Task Load() { }

	[AsyncStateMachine(typeof(<Unload>d__11))]
	public override Task Unload() { }

}

