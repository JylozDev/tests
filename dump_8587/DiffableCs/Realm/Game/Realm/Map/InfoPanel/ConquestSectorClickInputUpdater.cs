namespace Game.Realm.Map.InfoPanel;

public class ConquestSectorClickInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public ConquestSectorClickInputUpdater <>4__this; //Field offset: 0x10
		public SectorDescription sectorDescription; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal void <Update>b__0() { }

	}

	[CompilerGenerated]
	private struct <SendCancelBet>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ConquestSectorClickInputUpdater <>4__this; //Field offset: 0x28
		public SectorDescription sectorDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly IRoomConnection _regionUser; //Field offset: 0x18
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x20
	private readonly ClickButtonView _clickButtonView; //Field offset: 0x28
	private readonly Action _onOpenConquestDialog; //Field offset: 0x30
	private readonly InputActions _inputActions; //Field offset: 0x38
	private readonly ClanModel _clanModel; //Field offset: 0x40
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x48
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x50
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x58
	private bool _isInProgress; //Field offset: 0x60

	public ConquestSectorClickInputUpdater(GlobalModel globalModel, RealmModel realmModel, IRoomConnection regionUser, ClanLocalization clanLocalization, ClickButtonView clickButtonView, Action onOpenConquestDialog, InputActions inputActions) { }

	[AsyncStateMachine(typeof(<SendCancelBet>d__13))]
	private void SendCancelBet(SectorDescription sectorDescription) { }

	public override void Update() { }

}

