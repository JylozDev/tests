namespace Game.Battle.Taxes.Dialog;

public class TaxCollectionDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public TaxCollectionDialogInputHandler <>4__this; //Field offset: 0x10
		public GlobalModel globalModel; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__1() { }

		internal void <.ctor>b__2() { }

	}

	[CompilerGenerated]
	private struct <SendTakeTaxMessage>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public TaxCollectionDialogInputHandler <>4__this; //Field offset: 0x28
		public Message message; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly TaxCollectionDialogModel _dialogModel; //Field offset: 0x10
	private readonly TaxCollectionDialogView _dialogView; //Field offset: 0x18
	private readonly GlobalUISoundModel _globalUiSoundModel; //Field offset: 0x20
	private readonly BattleUISoundModel _battleUsSoundModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly IRoomConnections _roomConnections; //Field offset: 0x38
	private readonly GlobalLocalizationKeys _localizationKeys; //Field offset: 0x40
	private readonly Dictionary<TaxType, Action> _takeTaxHandlers; //Field offset: 0x48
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

	public TaxCollectionDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, TaxCollectionDialogModel dialogModel, TaxCollectionDialogView dialogView, IRoomConnections roomConnections, InputActions inputActions, GlobalLocalizationKeys localizationKeys) { }

	private void Close() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	[AsyncStateMachine(typeof(<SendTakeTaxMessage>d__10))]
	private void SendTakeTaxMessage(Message message) { }

	private void TakeTax() { }

}

