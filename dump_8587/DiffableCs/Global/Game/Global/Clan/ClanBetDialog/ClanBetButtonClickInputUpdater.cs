namespace Game.Global.Clan.ClanBetDialog;

public class ClanBetButtonClickInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanRankDescription, Boolean> <>9__27_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OnClanBetOrCancelImplementation>b__27_1(ClanRankDescription rank) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public ClanBetButtonClickInputUpdater <>4__this; //Field offset: 0x10
		public ModalTransferCoinModel modalTransferCoinModel; //Field offset: 0x18

		public <>c__DisplayClass27_0() { }

		internal void <OnClanBetOrCancelImplementation>b__0() { }

	}

	[CompilerGenerated]
	private struct <OnApply>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanBetButtonClickInputUpdater <>4__this; //Field offset: 0x28
		public ModalTransferCoinModel modalTransferCoinModel; //Field offset: 0x30
		public ProtectionContext protectionContext; //Field offset: 0x38
		private Message <message>5__2; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnCancelBet>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public ClanBetButtonClickInputUpdater <>4__this; //Field offset: 0x28
		private Message <message>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly IRoomConnection _regionUser; //Field offset: 0x20
	private readonly ScreenModel _parentScreen; //Field offset: 0x28
	private readonly ClickButtonView _clickButtonView; //Field offset: 0x30
	private readonly ClickButtonView _cancelButtonView; //Field offset: 0x38
	private readonly InputActions _inputActions; //Field offset: 0x40
	private readonly ProtectionContext _protectionContext; //Field offset: 0x48
	private readonly ClanLocalization _clanLocalization; //Field offset: 0x50
	private readonly IRoomConnections _roomConnections; //Field offset: 0x58
	private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig; //Field offset: 0x60
	private readonly ScreenModel _screenModel; //Field offset: 0x68
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x70
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x78
	private readonly ISetNow _now; //Field offset: 0x80
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x88
	private readonly Text<Money> _coinsLessThanMinimalBet; //Field offset: 0x90
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x98
	private readonly ClanConquestObjectTypeViewDescriptions _clanConquestObjectTypeViewDescriptions; //Field offset: 0xA0
	private readonly ClanBattleCompetitorsTeamsSizeViewDescriptions _clanBattleCompetitorsTeamsSizeViewDescriptions; //Field offset: 0xA8
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0xB0
	private readonly List<IUpdater> _updaters; //Field offset: 0xB8
	private bool _inProgress; //Field offset: 0xC0

	public ClanBetButtonClickInputUpdater(GlobalModel globalModel, ScreenModel parentScreen, GlobalScreenContent globalScreenContent, ClickButtonView clickButtonView, ClickButtonView cancelButtonView, InputActions inputActions, ProtectionContext protectionContext, IRoomConnections roomConnections, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig) { }

	[AsyncStateMachine(typeof(<OnApply>d__29))]
	private void OnApply(ProtectionContext protectionContext, ModalTransferCoinModel modalTransferCoinModel) { }

	[AsyncStateMachine(typeof(<OnCancelBet>d__28))]
	private void OnCancelBet() { }

	private void OnClanBet() { }

	private void OnClanBetOrCancelImplementation() { }

	private void OnClanCancel() { }

	public override void Update() { }

}

