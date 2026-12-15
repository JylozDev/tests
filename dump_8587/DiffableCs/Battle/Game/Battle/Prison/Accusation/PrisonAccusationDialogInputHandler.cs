namespace Game.Battle.Prison.Accusation;

public class PrisonAccusationDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <SendMessage>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PrisonAccusationDialogInputHandler <>4__this; //Field offset: 0x28
		public IMessage message; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PrisonAccusationDialogModel _dialogModel; //Field offset: 0x10
	private readonly PrisonAccusationView _dialogView; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly IRoomConnections _roomConnections; //Field offset: 0x30
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x38
	private bool _isProgress; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x48

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public PrisonAccusationDialogInputHandler(GlobalModel globalModel, PrisonAccusationDialogModel dialogModel, PrisonAccusationView dialogView, InputActions inputActions, IRoomConnections roomConnections, GlobalLocalizationKeys localizationKeys, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void Close() { }

	private void CloseAccusation() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	[AsyncStateMachine(typeof(<SendMessage>d__15))]
	private void SendMessage(IMessage message) { }

	private void Submit() { }

	private void SubmitAccusation() { }

	private void SubmitDeviation() { }

	private void SubmitImprisonment() { }

	private void SubmitSurrender() { }

}

