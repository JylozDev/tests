namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "driveInput", "steeringInput", "handBrakeInput", "carMoveInput", "controlOwner", "handBrake", "carDescription", "linearVelocity", "transform", "steering", "sleepTickData", "stateTickData", "horn", "burnoutInput", "transformTickData", "burnoutTickData", "vehicleSeatsModel", "engine", null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null})]
public abstract class CarControllerApplyCarInputByDriverSystem : System<ValueTuple`8<PhysicsBodyId, CarDriveInputModel, CarSteeringInputModel, CarHandBrakeInputModel, IPrimitiveModel`1<CarMoveInputDescription>, CarControlOwnerModel, IPrimitiveModel`1<Boolean>, ValueTuple`8<CarDescription, VelocityModel, VehicleTransformModel, CarSteeringModel, VehicleSleepTickDataModel, CarStateTickDataModel, IPrimitiveModel`1<Boolean>, ValueTuple`5<CarBurnoutInputModel, VehicleTransformTickDataModel, CarBurnoutTickDataModel, VehicleSeatsModel, VehicleEngineModel>>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x40

	protected CarControllerApplyCarInputByDriverSystem(PhysicsSceneModel physicsSceneModel, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	private static void ResolveDriverAtLookRearviewMirror(VelocityModel linearVelocity, VehicleTransformModel transform, CarMoveInputDescription moveInput, CarDriveInputModel driveInput, long now) { }

	protected virtual void Tick(ITick tick) { }

	protected abstract void UpdateImmunitiesDueToInputInVehicle(VehicleSeatsModel vehicleSeatsModel, long now, Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

}

