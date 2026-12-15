namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "controlOwner", "thrustInput", "engine", "tiltInput", "rotationInput", "sleepTickData", "vehicleSeatsModel", null})]
public abstract class HelicopterControllerApplyHelicopterInputByDriverSystem : System<ValueTuple`8<PhysicsBodyId, HelicopterControlOwnerModel, HelicopterThrustInputModel, VehicleEngineModel, HelicopterTiltInputModel, HelicopterRotationInputModel, VehicleSleepTickDataModel, ValueTuple`1<VehicleSeatsModel>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x40

	protected HelicopterControllerApplyHelicopterInputByDriverSystem(PhysicsSceneModel physicsSceneModel, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	private float GetRotationInput(BattleCharacterHelicopterInputModel driverHelicopterInput, bool isEngineSpeedEnoughForHandling) { }

	private float GetThrustInput(BattleCharacterHelicopterInputModel driverHelicopterInput, bool isEngineSpeedEnoughForHandling) { }

	private ValueTuple<Single, Single> GetTiltInput(BattleCharacterHelicopterInputModel driverHelicopterInput, bool isEngineSpeedEnoughForHandling) { }

	protected virtual void Tick(ITick tick) { }

	protected abstract void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

}

