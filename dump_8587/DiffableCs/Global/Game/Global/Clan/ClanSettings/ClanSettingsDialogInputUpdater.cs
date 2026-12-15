namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsDialogInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private struct <OnCreate>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanSettingsDialogInputUpdater <>4__this; //Field offset: 0x28
		private string <name>5__2; //Field offset: 0x30
		private string <tag>5__3; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnSave>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanSettingsDialogInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ClanSettingsDialogView _dialogView; //Field offset: 0x18
	private readonly ClanSettingsDialogModel _dialogModel; //Field offset: 0x20
	private readonly int _emblemsPerPage; //Field offset: 0x28
	private readonly IRoomConnections _roomConnections; //Field offset: 0x30
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x38
	private readonly ICoinsReadonlyModel _coinsModel; //Field offset: 0x40
	private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler; //Field offset: 0x48
	private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler; //Field offset: 0x50
	private readonly ClanModel _clanModel; //Field offset: 0x58
	private readonly UserTimeModel _timeModel; //Field offset: 0x60
	private bool _isProcess; //Field offset: 0x68
	private bool _hasClan; //Field offset: 0x69

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 40
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ClanSettingsDialogInputUpdater(GlobalModel globalModel, ClanSettingsDialogView dialogView, InputActions inputActions, ClanSettingsDialogModel dialogModel, ClickableItemsModel<Int32> emblemClickableItemsModel, int emblemsPerPage, IRoomConnections roomConnections, ClanLocalization clanLocalization, ICoinsReadonlyModel coinsModel) { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private bool IsEditingText() { }

	private bool IsInputFieldFocused() { }

	private bool IsSubmitTriggered() { }

	private void OnClose() { }

	[AsyncStateMachine(typeof(<OnCreate>d__16))]
	private void OnCreate() { }

	private void OnCreateAndEdit() { }

	private void OnEmblemClicked(int index) { }

	private void OnNextPage() { }

	private void OnPrevPage() { }

	[AsyncStateMachine(typeof(<OnSave>d__17))]
	private void OnSave() { }

}

