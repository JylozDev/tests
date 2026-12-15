namespace Game.Battle.CurrencyExchange;

public class CurrencyExchangeDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <OnExchange>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CurrencyExchangeDialogInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly CurrencyExchangeDialogModel _dialogModel; //Field offset: 0x10
	private readonly CurrencyExchangeDialogView _dialogView; //Field offset: 0x18
	private readonly IRoomConnections _roomConnections; //Field offset: 0x20
	private readonly GlobalUISoundModel _globalUiSoundModel; //Field offset: 0x28
	private readonly BattleUISoundModel _battleUiSoundModel; //Field offset: 0x30
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x40
	private bool _isRequesting; //Field offset: 0x48
	private readonly ValueTuple<InputMask, IUpdater>[] _defaultHandler; //Field offset: 0x50
	private readonly ValueTuple<InputMask, IUpdater>[] _inputFieldHandler; //Field offset: 0x58

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 66
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public CurrencyExchangeDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, InputModel tooltipInputModel, InputActions inputActions, IRoomConnections roomConnections, UpdaterPool updaterPool, CurrencyExchangeDialogView dialogView, GlobalLocalizationKeys globalLocalizationKeys, IRegisterDisposable registerDisposable) { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnAmountValueChanged() { }

	private void OnClose() { }

	private void OnDecreaseAmount() { }

	[AsyncStateMachine(typeof(<OnExchange>d__19))]
	private void OnExchange() { }

	private void OnExchangeButton() { }

	private void OnIncreaseAmount() { }

}

