namespace ClientCore.Prediction.PredictableWorld;

public interface IPredictableWorld
{

	public void AddBattleCharacter(int id, BattleCharacterModel model) { }

	public void AddBattleCharacterWithPhysicsPrediction(int id, BattleCharacterModel model) { }

	public void AddCar(int id, CarModel model) { }

	public void AddCarWithPartialPrediction(int id, CarModel model) { }

	public void AddHelicopter(int id, HelicopterModel model) { }

	public void AddHelicopterWithPartialPrediction(int id, HelicopterModel model) { }

	public void Initialize(BattleModeDescription battleMode, int tickPeriod, PhysicsSceneModel scene, HitBoxesModel hitBoxesModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, ContentCacheModel contentCacheModel, int snapshotsHistorySize, LastSimulatedTickModel lastSimulatedTickModel, LocationDescription locationDescription, PredictionExtraTimeModel predictionExtraTimeModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, IPredictionWorldEntitiesModel predictionWorldEntitiesModel, CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel, ISettlementHelperModel settlementHelperModel, SettlementModel settlementModel, IPartyMemberAccessModel partyMemberAccessModel, SettlementBonusModel settlementBonusModel, IVehiclesCollisionsModel vehiclesCollisionsModel, IVehicleCollisionsWithBreakableCollidersModel vehicleCollisionsWithBreakableCollidersModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, IWorldWaterZonesModel worldWaterZonesModel, IBroadPhaseCallback physicsBroadPhaseCallback, INarrowPhaseCallback physicsNarrowPhaseCallback, CommonProlongedInteractionHandlersModel commonProlongedInteractionHandlers) { }

	public void RemoveBattleCharacter(int id) { }

	public void RemoveBattleCharacterWithPhysicsPrediction(int id) { }

	public void RemoveCar(int id) { }

	public void RemoveCarWithPartialPrediction(int id) { }

	public void RemoveHelicopter(int id) { }

	public void RemoveHelicopterWithPartialPrediction(int id) { }

	public void Tick(ITick tick) { }

}

