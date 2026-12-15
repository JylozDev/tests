namespace Game.Battle.Prison.Rename;

public class RenameUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public RenameUpdater <>4__this; //Field offset: 0x10
		public ModalInputFieldModel inputField; //Field offset: 0x18
		public ModalDialogData dialogData; //Field offset: 0x20

		public <>c__DisplayClass14_0() { }

		internal void <OpenDialog>b__0() { }

	}

	[CompilerGenerated]
	private struct <SendRename>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RenameUpdater <>4__this; //Field offset: 0x28
		public ModalDialogData dialogData; //Field offset: 0x30
		public string nickname; //Field offset: 0x38
		public ModalInputFieldModel inputField; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly InputModel _renameInputModel; //Field offset: 0x18
	private readonly IRoomConnection _userRoomConnection; //Field offset: 0x20
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x28
	private readonly PrisonLocalization _localization; //Field offset: 0x30
	private readonly NicknameValidationDescription _validationDescription; //Field offset: 0x38
	private readonly IDisposableContent<WhitespacesTrimInputValidator> _validatorContent; //Field offset: 0x40
	private bool _isDialogOpened; //Field offset: 0x48
	private bool _isSending; //Field offset: 0x49
	private bool _isWaitingResult; //Field offset: 0x4A
	private bool _wasRenameStarted; //Field offset: 0x4B
	private string _requestedNickname; //Field offset: 0x50

	public RenameUpdater(GlobalModel globalModel, InputModel renameInputModel, IRoomConnection userRoomConnection, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	private bool CanSubmit() { }

	private void FinishWaitingResult(Text notification) { }

	private void OnDialogClosed() { }

	private void OpenDialog() { }

	[AsyncStateMachine(typeof(<SendRename>d__17))]
	private void SendRename(string nickname, ModalInputFieldModel inputField, ModalDialogData dialogData) { }

	private void Submit(ModalInputFieldModel inputField, ModalDialogData dialogData) { }

	public override void Update() { }

	private void UpdateResult() { }

	private bool ValidateAdvice(string name, out IText error) { }

	private bool ValidateFinal(string name, out IText error) { }

}

