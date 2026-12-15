namespace ClientCore.Prediction.PredictionSimulation;

public class PredictionSimulation : IPredictionSimulation
{
	private readonly IPredictableWorld _world; //Field offset: 0x10
	private readonly IPredictedInputsModel _predictedInputsModel; //Field offset: 0x18
	private readonly IPredictionWorldEntitiesModel _predictionWorldEntitiesModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly SetTick _tick; //Field offset: 0x30
	private BattleCharacterModel _player; //Field offset: 0x38

	public PredictionSimulation(BattleModeDescription battleMode, IPredictedInputsModel predictedInputsModel, TimeModel time, PhysicsSceneModel scene, HitBoxesModel hitBoxesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, ContentCacheModel contentCacheModel, int snapshotsHistorySize, LastSimulatedTickModel lastSimulatedTickModel, LocationDescription locationDescription, PredictionExtraTimeModel predictionExtraTimeModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, ISettlementHelperModel settlementHelperModel, SettlementModel settlementModel, IPartyMemberAccessModel partyMemberAccessModel, SettlementBonusModel settlementBonusModel, IVehiclesCollisionsModel vehiclesCollisionsModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, IWorldWaterZonesModel worldWaterZonesModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel, IBroadPhaseCallback physicsBroadPhaseCallback, INarrowPhaseCallback physicsNarrowPhaseCallback, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers) { }

	public override void AddBattleCharacterAsPlayer(BattleCharacterModel model) { }

	public override void AddBattleCharacterWithPhysicsPrediction(BattleCharacterModel model) { }

	public override void AddCar(CarModel model) { }

	public override void AddCarWithPartialPrediction(CarModel model) { }

	public override void AddHelicopter(HelicopterModel model) { }

	public override void AddHelicopterWithPartialPrediction(HelicopterModel model) { }

	public override bool ContainsReconciliationVehicles() { }

	public override bool IsAnyPredictionEntity(int entityId) { }

	public override bool IsPartialPredictionEntity(int entityId) { }

	public override bool IsPhysicsPredictionEntity(int entityId) { }

	public override bool IsPredictionEntity(int entityId) { }

	public override void Remove(int entityId) { }

	private void SetTickInput(long tickIndex) { }

	public override void Simulate(long tickIndex) { }

}

