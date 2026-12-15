namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "bodyId", "steering", "carDescription", "transformTickData", "sleepTickData", "wheels", "wheelDescription", "wheelLinkTickData", "wheelGroundTickData", "wheelFrictionTickData"})]
public class CarControllerWheelMovementDataSystem : System<ValueTuple`7<Int32, PhysicsBodyId, CarSteeringModel, CarDescription, VehicleTransformTickDataModel, VehicleSleepTickDataModel, ValueTuple`4<VehicleWheelDescription, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x40
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x48
	private readonly Single[] _floatData; //Field offset: 0x50

	public CarControllerWheelMovementDataSystem(PhysicsSceneModel physicsSceneModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	private float CalculateWheelSteeringAngleForWheel(float carSteeringAngle, bool isForwardWheel, bool isLeftWheel, CarDescription carDescription) { }

	protected virtual void Tick(ITick tick) { }

}

