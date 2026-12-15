namespace Game.MainMenu;

public class MainMenuModalDialogFactory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public ModalDialogBuilder builder; //Field offset: 0x10
		public MainMenuModalDialogFactory <>4__this; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <ShowEarlyAccessDialog>g__PrimaryButtonAction|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public MainMenuModalDialogFactory <>4__this; //Field offset: 0x10
		public Action onCancelAction; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <ShowEditNickname>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_1
	{
		public string originalValue; //Field offset: 0x10
		public <>c__DisplayClass20_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass20_1() { }

		internal void <ShowEditNickname>b__1() { }

	}

	[CompilerGenerated]
	private struct <OnNicknameSubmit>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public MainMenuModalDialogFactory <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SetNickname>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public MainMenuModalDialogFactory <>4__this; //Field offset: 0x10
		public string nickname; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal enum EditNicknameMode : int
	{
		Cancel = 0,
		Back = 1,
	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly MainMenuModel _mainMenuModel; //Field offset: 0x18
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x20
	private readonly MainMenuScreenContent _mainMenuScreenContent; //Field offset: 0x28
	private readonly InputActions _inputActions; //Field offset: 0x30
	private readonly IRoomConnection _userRoomConnection; //Field offset: 0x38
	private readonly ModalInputFieldModel _nicknameInputField; //Field offset: 0x40
	private readonly NicknameValidationDescription _nicknameValidationDescription; //Field offset: 0x48
	private readonly Event _mainClick; //Field offset: 0x50
	private readonly GameObject _objectEventView; //Field offset: 0x58
	private bool _inProgress; //Field offset: 0x60
	private ModalDialogData _editNicknameDataModel; //Field offset: 0x68
	private Action _onNicknameSubmittedAction; //Field offset: 0x70
	private string _nicknameDraft; //Field offset: 0x78

	public MainMenuModalDialogFactory(GlobalModel globalModel, GameObject objectEventView, MainMenuModel mainMenuModel, GlobalScreenContent globalScreenContent, MainMenuScreenContent mainMenuScreenContent, InputActions inputActions, IRoomConnection userRoomConnection, WhitespacesTrimInputValidator inputValidator) { }

	[CompilerGenerated]
	private void <ShowEarlyAccessDialog>g__DontShowDialogAgain|15_1() { }

	private bool FinalValidator(string name, out IText error) { }

	private void JoinDiscord() { }

	private bool NotifyValidator(string name, out IText error) { }

	[AsyncStateMachine(typeof(<OnNicknameSubmit>d__21))]
	private void OnNicknameSubmit() { }

	private void PlayClickSound() { }

	private void Quit() { }

	[AsyncStateMachine(typeof(<SetNickname>d__22))]
	private IAwaiter<Boolean> SetNickname(string nickname) { }

	public void ShowEarlyAccessDialog(Action onCloseAction) { }

	public void ShowEditNickname(EditNicknameMode editNicknameMode, Action onNicknameSubmittedAction = null, Action onCancelAction = null) { }

	public void ShowQuitDialog() { }

	public void ShowRealmSystemRequirementsDialog() { }

}

