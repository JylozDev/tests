namespace Game.Global.Clan.ClanDialog;

public class ClanAnnouncementInputUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <OnSave>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanAnnouncementInputUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x18
	private readonly ClanAnnouncementView _view; //Field offset: 0x20
	private readonly IRoomConnections _roomConnections; //Field offset: 0x28
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x30
	private readonly IUpdater _updaters; //Field offset: 0x38
	private bool _isProgress; //Field offset: 0x40

	public ClanAnnouncementInputUpdater(GlobalModel globalModel, ClanDialogModel dialogModel, ClanAnnouncementView view, InputActions inputs, IRoomConnections roomConnections, ClanLocalization clanLocalization) { }

	private void OnEndEdit() { }

	[AsyncStateMachine(typeof(<OnSave>d__10))]
	private void OnSave() { }

	private void OnSwapEdit() { }

	public override void Update() { }

}

