namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterEntityModelUpdater : IUpdater
{
	private readonly BattleCharacterModel _server; //Field offset: 0x10
	private readonly IUpdater _idleUpdater; //Field offset: 0x18
	private readonly IUpdater _updater; //Field offset: 0x20

	public BattleCharacterEntityModelUpdater(BattleCharacterEntityModel entityModel, BattleModel battleModel, IDataTickModel dataTickModel, TimeModel time, RaycastModel raycastModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent content, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, PredictionSimulationModel predictionSimulationModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

