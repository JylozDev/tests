namespace Game.Global;

public class RealmScreenFactory : ScreenFactory
{
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly InputActions _inputActions; //Field offset: 0x28
	private readonly InputHandlersManager _inputHandlersManager; //Field offset: 0x30
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x38
	private readonly BuiltInScreenContent _builtInScreenContent; //Field offset: 0x40
	private readonly RealmScreenContent _realmScreenContent; //Field offset: 0x48
	private readonly Transform _serverNotificationsContainer; //Field offset: 0x50
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x58
	private readonly IRoomConnections _roomConnections; //Field offset: 0x60
	private readonly RoomConnectionInfo _regionUserConnectionInfo; //Field offset: 0x68
	private readonly UiContainersView _uiContainersView; //Field offset: 0x70
	private readonly GameConfig _gameConfig; //Field offset: 0x78
	private readonly InventoryItemViewDescriptions _inventoryItemViewDescriptions; //Field offset: 0x80
	private readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions; //Field offset: 0x88
	private readonly RealmGridView _realmGridView; //Field offset: 0x90
	private readonly BuffAdapter _buffAdapter; //Field offset: 0x98
	private readonly UpdaterPool _updaterPool; //Field offset: 0xA0

	public RealmScreenFactory(RealmModel realmModel, GlobalModel globalModel, InputActions inputActions, InputHandlersManager inputHandlersManager, GlobalScreenContent globalScreenContent, RealmScreenContent realmScreenContent, BuiltInScreenContent builtInScreenContent, NetworkStatusModel networkStatusModel, IRoomConnections roomConnections, RoomConnectionInfo regionUserConnectionInfo, UiContainersView uiContainersView, GameConfig gameConfig, InventoryItemViewDescriptions inventoryItemViewDescriptions, InventoryItemTypeViewDescriptions inventoryItemTypeViewDescriptions, RealmGridView realmGridView, UpdaterPool updaterPool) { }

	[CompilerGenerated]
	private int <CreateBattlePassPremiumDialog>b__37_0() { }

	[CompilerGenerated]
	private bool <CreateClanDialogModel>b__28_0() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateBattlePassPremiumDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateBlackListDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateBuySettlementDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateChatDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanBattleEnterDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanDialogModel() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanInvitePopupView() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanRankDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanSearchDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateClanSettingsDialogModel() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateCodexDialogModel() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateConquestSectorDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateInfoPanelDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateLandOwnershipDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateMailDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateModalDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePartyManagerDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupClanDialogModel() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupNotificationDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreatePopupRealmLifeDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateReputationDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSettingDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSideMenuDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateSkinCenterDialog() { }

	private ValueTuple<IUpdater, IRegisterDisposable> CreateTutorialFinishDialog() { }

}

