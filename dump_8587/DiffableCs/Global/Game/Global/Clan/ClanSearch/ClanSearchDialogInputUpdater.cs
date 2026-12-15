namespace Game.Global.Clan.ClanSearch;

public class ClanSearchDialogInputUpdater : IInputHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public bool openedOnly; //Field offset: 0x10
		public ClanLanguageDescription language; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal bool <UpdateParametersFilter>b__0(ClanPreviewModel model) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public bool openedOnly; //Field offset: 0x10
		public ClanLanguageDescription language; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal bool <OnSearchValueChanged>b__0(ClanPreviewModel model) { }

	}

	[CompilerGenerated]
	private struct <OnClickSearch>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanSearchDialogInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnJoin>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanSearchDialogInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnSendRequest>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanSearchDialogInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ClanSearchDialogView _dialogView; //Field offset: 0x18
	private readonly ClanSearchDialogModel _dialogModel; //Field offset: 0x20
	private readonly IRoomConnections _roomConnections; //Field offset: 0x28
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly ValueTuple<InputMask, IUpdater>[] _focusedHandler; //Field offset: 0x40
	private readonly ValueTuple<InputMask, IUpdater>[] _idleHandler; //Field offset: 0x48
	private bool _isInProgress; //Field offset: 0x50

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 72
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	public ClanSearchDialogInputUpdater(GlobalModel globalModel, ClanSearchDialogView dialogView, InputActions inputActions, ClanSearchDialogModel dialogModel, ClickableItemsModel<String> clickableItems, IRoomConnections roomConnections, ClanLocalization clanLocalization, ModalInputFieldModel clanSearchInputFieldModel) { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private bool IsInputFieldFocused() { }

	private static bool IsMatch(bool openedOnly, ClanLanguageDescription language, ClanPreviewModel model) { }

	private void OnChangeLanguage(int index) { }

	private void OnClickClan(string id) { }

	[AsyncStateMachine(typeof(<OnClickSearch>d__16))]
	private void OnClickSearch() { }

	private void OnClickSearchWithSound() { }

	private void OnClose() { }

	[AsyncStateMachine(typeof(<OnJoin>d__18))]
	private void OnJoin() { }

	private void OnOnlyOpenedToggle(bool openedOnly) { }

	private void OnSearchValueChanged() { }

	[AsyncStateMachine(typeof(<OnSendRequest>d__19))]
	private void OnSendRequest() { }

	private void UpdateParametersFilter(bool openedOnly, ClanLanguageDescription language) { }

}

