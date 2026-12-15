namespace Game.Battle.EntityModel.BankManager;

public class OpenBankAccountInfoDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <SendOpenBankAccountMessage>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public OpenBankAccountInfoDialogInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly OpenBankAccountDialogModel _dialogModel; //Field offset: 0x10
	private readonly IRoomConnections _roomConnections; //Field offset: 0x18
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x20
	private readonly GlobalLocalizationKeys _globalLocalization; //Field offset: 0x28
	private readonly NotificationError _notificationError; //Field offset: 0x30
	private readonly CompositeButtonView _openButton; //Field offset: 0x38
	private bool _isSendingMessage; //Field offset: 0x40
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

	public OpenBankAccountInfoDialogInputHandler(GlobalModel globalModel, OpenBankAccountDialogModel dialogModel, InputActions inputActions, OpenBankAccountInfoDialogView dialogView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent) { }

	private void CloseDialog() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnOpenBankAccount() { }

	[AsyncStateMachine(typeof(<SendOpenBankAccountMessage>d__9))]
	private void SendOpenBankAccountMessage() { }

}

