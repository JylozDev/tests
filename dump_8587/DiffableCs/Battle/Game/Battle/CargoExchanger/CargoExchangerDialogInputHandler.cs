namespace Game.Battle.CargoExchanger;

public class CargoExchangerDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <OnDeal>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CargoExchangerDialogInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CargoExchangerDialogModel _dialogModel; //Field offset: 0x10
	private readonly IRoomConnections _roomConnections; //Field offset: 0x18
	private readonly CargoExchangerDialogView _dialogView; //Field offset: 0x20
	private readonly GlobalUISoundModel _globalUiSoundModel; //Field offset: 0x28
	private readonly BattleUISoundModel _battleUiSoundModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x40
	private bool _isInProgress; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x50

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public CargoExchangerDialogInputHandler(GlobalModel globalModel, CargoExchangerDialogModel dialogModel, InputActions inputActions, IRoomConnections roomConnections, CargoExchangerDialogView dialogView, BattleUISoundModel battleUiSoundModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localization, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClose() { }

	[AsyncStateMachine(typeof(<OnDeal>d__9))]
	private void OnDeal() { }

}

