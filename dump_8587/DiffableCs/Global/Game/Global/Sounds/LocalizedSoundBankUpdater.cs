namespace Game.Global.Sounds;

public class LocalizedSoundBankUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <Reload>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LocalizedSoundBankUpdater <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SoundBankContent _localizedBank; //Field offset: 0x18
	private string _requestedLanguage; //Field offset: 0x20
	private bool _isReloading; //Field offset: 0x28
	private bool _isDisposed; //Field offset: 0x29

	public LocalizedSoundBankUpdater(GlobalModel globalModel, SoundBankContent localizedBank, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	[AsyncStateMachine(typeof(<Reload>d__7))]
	private void Reload() { }

	public override void Update() { }

}

