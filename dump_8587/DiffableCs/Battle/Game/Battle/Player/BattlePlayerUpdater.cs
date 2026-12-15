namespace Game.Battle.Player;

public class BattlePlayerUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public InputHandlersManager inputHandlersManager; //Field offset: 0x10
		public IInputHandler inputHandler; //Field offset: 0x18

		public <>c__DisplayClass32_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IPredictedInputsModel _predictedInputsModel; //Field offset: 0x10
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x18
	private readonly IPredictedInputsModelUpdater _predictedInputsModelUpdater; //Field offset: 0x20
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x28
	private readonly IForceSendInputUpdater _forceSendInputUpdater; //Field offset: 0x30
	private readonly IBattleInputUpdater _battleInputUpdater; //Field offset: 0x38
	private readonly ISendBattleInputUpdater _sendBattleInputDataUpdater; //Field offset: 0x40
	private readonly ISimulatePreviousTicksUpdater _simulatePreviousTicksUpdater; //Field offset: 0x48
	private readonly ISimulateNewTickUpdater _simulateNewTickUpdater; //Field offset: 0x50
	private readonly IUpdater _playerSkeletonUpdater; //Field offset: 0x58
	private readonly IUpdater _characterControlEnabledUpdater; //Field offset: 0x60
	private readonly IUpdater _inputsUpdater; //Field offset: 0x68
	private readonly IUpdater _itemSendMessageUpdater; //Field offset: 0x70
	private readonly IUpdater _focusKeeperPositionUpdater; //Field offset: 0x78
	private readonly IUpdater _predictionExtraTimeModelUpdater; //Field offset: 0x80
	private readonly IUpdater _playerCargoSellsUpdater; //Field offset: 0x88
	private readonly IUpdater _hitBoxesUpdater; //Field offset: 0x90
	private readonly IUpdater _unsetItemUpdater; //Field offset: 0x98
	private readonly IUpdater _containerDeferredOpenUpdater; //Field offset: 0xA0
	private readonly IUpdater _playerVehicleSpawnersUpdater; //Field offset: 0xA8
	private readonly IUpdater _playerCopJobViewUpdater; //Field offset: 0xB0
	private readonly IUpdater _taxPointViewUpdater; //Field offset: 0xB8
	private readonly IUpdater _clearCharacterInSmokescreenModelUpdater; //Field offset: 0xC0
	private readonly IUpdater _regularGridUpdater; //Field offset: 0xC8
	private readonly IUpdater _particleEffectUpdater; //Field offset: 0xD0
	private readonly IUpdater _trafficLightSystemsUpdater; //Field offset: 0xD8
	private readonly IUpdater _playerTeleportUpdater; //Field offset: 0xE0
	private readonly IUpdater _battleToMainMenuUpdater; //Field offset: 0xE8
	private readonly IUpdater _copsChatUpdater; //Field offset: 0xF0
	private readonly IUpdater _battleChatInputUpdater; //Field offset: 0xF8
	private readonly IUpdater _locationConstraintIslandsUpdater; //Field offset: 0x100
	private readonly InventoryProgressItemModelUpdater _inventoryProgressUpdater; //Field offset: 0x108

	public BattlePlayerUpdater(IBattleInputDataModel battleInputDataModel, IPredictedInputsModel predictedInputsModel, TimeModel time, BattleModel battleModel, GlobalModel globalModel, IDataTickModel dataTickModel, IRoomConnections roomConnections, PredictionSimulationModel predictionSimulationModel, LastSimulatedTickModel lastSimulatedTickModel, IBattleEntitiesModel battleEntitiesModel, LocationScreenViewModel locationScreenViewModel, Transform topDialogParent, RoomConnectionInfo battleConnectionInfo, IRegisterDisposable registerDisposable, BattleScreenContent battleScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, IBattleUiView battleUiView, ITargetSubsystem targetSubsystem, AckSnapshotsModel ackSnapshotsModel, IRoomConnection roomConnection, HideObjectViewsDictionaryModel hideObjectViewsDictionaryModel, HitBoxesModel hitBoxesModel, HitBoxesModel playerDebugHitBoxesModel, BattleModeDescription battleMode, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, GlobalScreenContent globalScreenContent, NetworkStatusModel networkStatusModel, IBattleData battleData, ClickableItemsModel<CodexBuffsDescription> buffsClickableItemsModel, BattleSettingsDescription battleSettings, UpdaterPool updaterPool, SphereCastModel sphereCastModel) { }

	public override void Update() { }

}

