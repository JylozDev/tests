namespace ClientCore.Prediction;

public class PredictionSimulationModel
{
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x10
	private readonly IPredictionSimulation _simulation; //Field offset: 0x18
	private long _lastDataTickIndex; //Field offset: 0x20
	private readonly Dictionary<IDataModel, Int64> _dataTickIndexes; //Field offset: 0x28
	private readonly Dictionary<Int32, IDataModel> _entityToDataModel; //Field offset: 0x30

	public PredictionSimulationModel(BattleModeDescription battleMode, IDataTickModel dataTickModel, IPredictedInputsModel predictedInputsModel, TimeModel time, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, ContentCacheModel contentCacheModel, int snapshotsHistorySize, LastSimulatedTickModel lastSimulatedTickModel, LocationDescription locationDescription, PredictionExtraTimeModel predictionExtraTimeModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, ISettlementHelperModel settlementHelperModel, SettlementModel settlementModel, IPartyMemberAccessModel partyMemberAccessModel, SettlementBonusModel settlementBonusModel, IVehiclesCollisionsModel vehiclesCollisionsModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, IWorldWaterZonesModel worldWaterZonesModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel, IBroadPhaseCallback physicsBroadPhaseCallback, INarrowPhaseCallback physicsNarrowPhaseCallback, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers) { }

	public void AddBattleCharacterAsPlayer(IDataModel dataModel, BattleCharacterModel serverModel) { }

	public void AddBattleCharacterWithPhysicsPrediction(BattleCharacterModel serverModel) { }

	public void AddCar(IDataModel dataModel, CarModel serverModel) { }

	public void AddCarWithPartialPrediction(IDataModel dataModel, CarModel serverModel) { }

	public void AddHelicopter(IDataModel dataModel, HelicopterModel serverModel) { }

	public void AddHelicopterWithPartialPrediction(IDataModel dataModel, HelicopterModel serverModel) { }

	public bool IsDataForReconciliationUpdated() { }

	public bool IsDataForReconciliationUpdatedForEntity(int entityId) { }

	public bool IsNeedReconciliation() { }

	public bool IsPartialPredictionEntity(int entityId) { }

	public bool IsPartOfReconciliation(int entityId) { }

	public bool IsPhysicsPredictionEntity(int entityId) { }

	public bool IsPredictionEntity(int entityId) { }

	public void PrepareForReconciliation() { }

	private void PreparePartialPredictionForReconciliation() { }

	private void PreparePredictionDataForReconciliation(IDataModel dataModel) { }

	private void PreparePredictionForReconciliation() { }

	public void Remove(int entityId) { }

	public void Simulate(long tickIndex) { }

}

