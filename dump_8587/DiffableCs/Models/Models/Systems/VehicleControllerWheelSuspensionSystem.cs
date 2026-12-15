namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "bodyId", "suspensionSettings", "linksTickData", "sleepTickData", "wheels", "isPartialPrediction", "wheelLoad", "wheelLink", "wheelGround", "wheelSuspension", "primitive", "wheelSpring"})]
public abstract class VehicleControllerWheelSuspensionSystem : System<ValueTuple`7<Int32, PhysicsBodyId, VehicleSuspensionSettingsModel, VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple`6<VehicleWheelLoadTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, VehicleWheelSuspensionTickDataModel, IPrimitiveModel`1<Boolean>, VehicleWheelSpringModel>[], Boolean>>
{
	private const float _possibleContactDepth = 0,01; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel; //Field offset: 0x40
	private readonly ITriggersEventsModel _triggersEventsModel; //Field offset: 0x48
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x50
	private readonly float _invDt; //Field offset: 0x58
	private readonly float _invSqrDt; //Field offset: 0x5C

	protected VehicleControllerWheelSuspensionSystem(PhysicsSceneModel physicsSceneModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, float tickDeltaTime, ITriggersEventsModel triggersEventsModel, PhysicsBodiesModel physicsBodiesModel) { }

	protected abstract void DebugLogSpringLength(int entityId, int wheelIndex, float springLengthFromData, float springLengthCalculated) { }

	protected abstract void DebugLogSuspension(int entityId, int wheelIndex, float springContactDepth, float springContactSpeed, float contactDepth, float contactSpeed, float stiffness, float damper, float linkVelocityAlongSuspensionDirection, float idleForce, float stiffnessForce, float damperForce, float suspensionTotalForce) { }

	protected virtual void Tick(ITick tick) { }

}

