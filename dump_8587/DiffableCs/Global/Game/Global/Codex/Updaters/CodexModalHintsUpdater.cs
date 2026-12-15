namespace Game.Global.Codex.Updaters;

public class CodexModalHintsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public CodexModalHintsUpdater <>4__this; //Field offset: 0x10
		public CodexDescription page; //Field offset: 0x18
		public Action action; //Field offset: 0x20

		public <>c__DisplayClass13_0() { }

		internal void <ShowHint>g__OnCloseClick|1() { }

		internal void <ShowHint>g__OnClosed|2() { }

		internal void <ShowHint>g__OnConfirm|0() { }

	}

	[CompilerGenerated]
	private struct <UnlockCodexEntry>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CodexModalHintsUpdater <>4__this; //Field offset: 0x28
		public CodexDescription codex; //Field offset: 0x30
		public bool isFinished; //Field offset: 0x38
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IRoomConnection _roomConnection; //Field offset: 0x10
	private readonly InputActions _inputActions; //Field offset: 0x18
	private readonly GameSettingsModel _gameSettingsModel; //Field offset: 0x20
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private readonly ClientCodexModel _clientCodexModel; //Field offset: 0x30
	private readonly CodexDialogModel _codexDialogModel; //Field offset: 0x38
	private readonly CodexViewDescriptions _codexViewDescriptions; //Field offset: 0x40
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x48
	private readonly PresentationModel _presentationModel; //Field offset: 0x50
	private readonly IText _okString; //Field offset: 0x58
	private readonly HashSet<CodexDescription> _inProgress; //Field offset: 0x60

	public CodexModalHintsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions) { }

	private void ShowHint(CodexDescription page, Action action, CodexViewDescription viewDescription) { }

	[AsyncStateMachine(typeof(<UnlockCodexEntry>d__14))]
	private void UnlockCodexEntry(CodexDescription codex, bool isFinished) { }

	public override void Update() { }

}

