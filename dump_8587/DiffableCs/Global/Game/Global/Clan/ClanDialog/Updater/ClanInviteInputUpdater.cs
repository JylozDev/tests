namespace Game.Global.Clan.ClanDialog.Updater;

public class ClanInviteInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public ModalInputFieldModel inputField; //Field offset: 0x10
		public Action confirm; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		internal void <WrapInputConfirm>b__0() { }

	}

	[CompilerGenerated]
	private struct <OnInviteConfirm>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanInviteInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int _publicIdMinLength = 8; //Field offset: 0x0
	private static readonly int _publicIdMaxLength; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x18
	private readonly IRoomConnections _roomConnections; //Field offset: 0x20
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly IUpdater _clickUpdater; //Field offset: 0x38
	private readonly ModalInputFieldModel _modalInputField; //Field offset: 0x40
	private readonly string _originalValue; //Field offset: 0x48
	private bool _isProgress; //Field offset: 0x50

	private static ClanInviteInputUpdater() { }

	public ClanInviteInputUpdater(GlobalModel globalModel, ClanDialogModel dialogModel, IRoomConnections roomConnections, ClanLocalization clanLocalization, ClickButtonView inviteButtonView, GlobalScreenContent globalScreenContent, TextValidator validator) { }

	private bool FinalValidation(string input, out IText error) { }

	private void OnInvite() { }

	private void OnInviteCancel() { }

	[AsyncStateMachine(typeof(<OnInviteConfirm>d__15))]
	private void OnInviteConfirm() { }

	public override void Update() { }

	private Action WrapInputConfirm(Action confirm, ModalInputFieldModel inputField) { }

}

