namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "carDescription", "steering", "steeringSettings", "sleepTickData", "carStateTickData", "isAvailableToFlipModel", "wheels", "isPartialPrediction", null, null})]
public class CarControllerFlipSystem : System<ValueTuple`8<PhysicsBodyId, CarDescription, CarSteeringModel, CarSteeringSettingsModel, VehicleSleepTickDataModel, CarStateTickDataModel, IPrimitiveModel`1<Boolean>, ValueTuple`2<VehicleWheelGroundTickDataModel[], Boolean>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly float _tickDeltaTime; //Field offset: 0x40

	public CarControllerFlipSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime) { }

	private bool IsCarAvailableForFlip(ref RigidBodyData body, VehicleWheelGroundTickDataModel[] wheels, CarDescription carDescription) { }

	private bool IsCarVelocitiesAvailableForFlip(ref RigidBodyData body, CarDescription carDescription) { }

	protected virtual void Tick(ITick tick) { }

}

