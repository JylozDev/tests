namespace Game.Battle.EntityModel.Player;

public class PlayerEntityModelUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public BattleModel battleModel; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal void <.ctor>b__0() { }

		internal void <.ctor>b__3(int id) { }

		internal void <.ctor>b__4(int id) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_1
	{
		public BattleCharacterModel serverModel; //Field offset: 0x10
		public PlayerClientModel client; //Field offset: 0x18

		public <>c__DisplayClass14_1() { }

		internal bool <.ctor>b__1() { }

		internal bool <.ctor>b__2() { }

	}

	private readonly BattleCharacterModel _serverModel; //Field offset: 0x10
	private readonly IBattleEntityDataModels _battleEntityDataModels; //Field offset: 0x18
	private readonly IUpdater _updater; //Field offset: 0x20
	private readonly IUpdater _idleUpdater; //Field offset: 0x28
	private readonly IUpdater _inVehicleUpdater; //Field offset: 0x30
	private readonly IUpdater _arrestingUpdater; //Field offset: 0x38
	private readonly IUpdater _deathUpdater; //Field offset: 0x40
	private readonly IUpdater _knockedOutUpdater; //Field offset: 0x48
	private readonly IUpdater _knockedDownUpdater; //Field offset: 0x50
	private readonly IUpdater _inPredictedVehicleUpdater; //Field offset: 0x58
	private readonly IUpdater _inventoryUpdater; //Field offset: 0x60
	private readonly IUpdater _hiddenUpdater; //Field offset: 0x68
	private readonly IUpdater _beforeStatesUpdater; //Field offset: 0x70
	private readonly ProfilerMarker _marker; //Field offset: 0x78

	public PlayerEntityModelUpdater(BattleModel battleModel, PlayerEntityModel entityModel, GlobalModel globalModel, TimeModel time, IBattleEntitiesModel battleEntitiesModel, IBattleEntityDataModels battleEntityDataModels, IDataTickModel dataTickModel, BattleScreenContent content, SensitivityModel sensitivityModel, float armorVisibleTime, BattleScreenView battleScreenView, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, SphereCastModel sphereCastModel, DisconnectInfoModel disconnectInfoModel) { }

	public override void Update() { }

}

