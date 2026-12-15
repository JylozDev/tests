namespace Game.Global.Clan.ClanBattleEnterDialog;

public class ClanBattleEnterDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <Enter>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanBattleEnterDialogInputHandler <>4__this; //Field offset: 0x28
		private Message <message>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18
	private readonly ClanBattleEnterDialogModel _dialogModel; //Field offset: 0x20
	private readonly InputActions _inputActions; //Field offset: 0x28
	private readonly IRoomConnections _roomConnections; //Field offset: 0x30
	private readonly ClanBattleEnterDialogView _dialogView; //Field offset: 0x38
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x40
	private readonly PartyLocalization _partyLocalization; //Field offset: 0x48
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x50
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x58
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x60
	private readonly ChangeBuffer<Boolean> _dontShowAgain; //Field offset: 0x68
	private readonly PartyModel _partyModel; //Field offset: 0x70
	private bool _inProgress; //Field offset: 0x78
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x80

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ClanBattleEnterDialogInputHandler(GlobalModel globalModel, GlobalScreenContent globalScreenContent, ClanBattleEnterDialogModel dialogModel, InputActions inputActions, IRoomConnections roomConnections, ClanBattleEnterDialogView dialogView, ClanLocalization clanLocalization, PartyLocalization partyLocalization) { }

	[CompilerGenerated]
	private void <OnSubmit>g__ConfirmEnter|18_0() { }

	private void CloseDialog() { }

	[AsyncStateMachine(typeof(<Enter>d__19))]
	private void Enter() { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnSubmit() { }

	private void SaveAndClose() { }

	private void SetSkipShowClanBattleEnter(bool result) { }

}

