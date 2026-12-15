namespace Game.Battle;

public class BattleScreenFactory : ScreenFactory
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public Func<ValueTuple`2<IUpdater, IRegisterDisposable>> action; //Field offset: 0x10
		public BattleScreenFactory <>4__this; //Field offset: 0x18
		public ScreenModel model; //Field offset: 0x20
		public Tag tags; //Field offset: 0x28

		public <>c__DisplayClass23_0() { }

		internal ValueTuple<IUpdater, IRegisterDisposable> <Add>g__Wrap|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public PlayerBattleModel playerBattleModel; //Field offset: 0x10
		public BattleScreenFactory <>4__this; //Field offset: 0x18
		public BattleCharacterModel battleCharacterModel; //Field offset: 0x20

		public <>c__DisplayClass57_0() { }

		internal int <CreateBattlePassPremiumDialog>b__0() { }

		internal LocalizedString <CreateBattlePassPremiumDialog>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <GetBattleDialogUpdaters>d__24 : IEnumerable<IUpdater>, IEnumerable, IEnumerator<IUpdater>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IUpdater <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private Tag tags; //Field offset: 0x24
		public Tag <>3__tags; //Field offset: 0x28
		private ScreenModel model; //Field offset: 0x30
		public ScreenModel <>3__model; //Field offset: 0x38
		public BattleScreenFactory <>4__this; //Field offset: 0x40

		private override IUpdater System.Collections.Generic.IEnumerator<Core.Updater.IUpdater>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetBattleDialogUpdaters>d__24(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IUpdater> System.Collections.Generic.IEnumerable<Core.Updater.IUpdater>.GetEnumerator() { }

		[DebuggerHidden]
		private override IUpdater System.Collections.Generic.IEnumerator<Core.Updater.IUpdater>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[Flags]
	internal enum Tag : int
	{
		None = 0,
		CloseOnDeathOrArrested = 1,
		InterruptOnActive = 4,
		CloseOnKnockout = 16,
		CloseOnHandcuffActive = 32,
		CloseOnKnockoutStart = 64,
		CloseOnExternalInfluences = 128,
	}

	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly BuiltInScreenContent _builtInScreenContent; //Field offset: 0x40
	private readonly InputActions _inputActions; //Field offset: 0x48
	private readonly UpdaterPool _updaterPool; //Field offset: 0x50
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x58
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x60
	private readonly IRoomConnections _roomConnections; //Field offset: 0x68
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x70
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x78
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x80
	private readonly UiContainersView _uiContainersView; //Field offset: 0x88
	private readonly IScheduler _scheduler; //Field offset: 0x90
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x98
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0xA0
	private readonly GameConfig _gameConfig; //Field offset: 0xA8
	private readonly IReadOnlyList<BuildingMapMarkerModel> _buildingMapMarkerModels; //Field offset: 0xB0
	private readonly BattleBuffAdapter _battleBuffAdapter; //Field offset: 0xB8

	public BattleScreenFactory(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, InputActions inputActions, UpdaterPool updaterPool, InputHandlersManager inputHandlersManager, NetworkStatusModel networkStatusModel, IRoomConnections roomConnections, RoomConnectionInfo battleConnectionInfo, CrouchStandUpModel crouchStandUpModel, IBattleEntitiesModel battleEntitiesModel, UiContainersView uiContainersView, IScheduler scheduler, LocationScreenViewModel locationScreenViewModel, InteractRaycastModel interactRaycastModel, GameConfig gameConfig) { }

	[CompilerGenerated]
	private bool <CreateClanDialogModel>b__46_0() { }

	[CompilerGenerated]
	private void <CreatePartyManagerDialog>b__28_0() { }

	[CompilerGenerated]
	private void <CreateTalkDialog>b__37_0() { }

	private void Add(ScreenModel model, Func<ValueTuple`2<IUpdater, IRegisterDisposable>> action, Tag tags) { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateAchievementsDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateBarterTraderDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateBattlePassPremiumDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateBlackListDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateCargoExchangerDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateChatDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanBattleDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanBattleEnterDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanDefendInfoDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanDialogModel() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanInvitePopupView() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanRankDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanSearchDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanSettingsDialogModel() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateCodexDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateCommunitySelectionDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateCopEquipDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateCurrencyExchangeDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateDeathDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateEmotionDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateInventoryDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateLandOwnershipDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateLaptopDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateMailDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateMapDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateModalDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateOpenBankAccountInfoDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePartyManagerDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePlayerContextMenu() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePoliceReinforcementInvitePopupView() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupClanDialogModel() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupNotificationDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePopUpPresentationDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePrisonAccusationDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateRentPlotInfoDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateReputationDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateRouletteDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSettingDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSideMenuDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSkinCenterDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSwitchRealmDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateTalkDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateTattooUnlockDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateTaxCollectionDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateTutorialFinishDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateUnlockDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateVendorTreeDialog() { }

	[IteratorStateMachine(typeof(<GetBattleDialogUpdaters>d__24))]
	private IEnumerable<IUpdater> GetBattleDialogUpdaters(ScreenModel model, Tag tags) { }

}

