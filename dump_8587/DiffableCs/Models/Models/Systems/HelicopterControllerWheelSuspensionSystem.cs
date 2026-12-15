namespace Models.Systems;

public class HelicopterControllerWheelSuspensionSystem : VehicleControllerWheelSuspensionSystem
{
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x60

	public HelicopterControllerWheelSuspensionSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, ITriggersEventsModel triggersEventsModel, PhysicsBodiesModel physicsBodiesModel) { }

	protected virtual void DebugLogSpringLength(int entityId, int wheelIndex, float springLengthFromData, float springLengthCalculated) { }

	protected virtual void DebugLogSuspension(int entityId, int wheelIndex, float springContactDepth, float springContactSpeed, float contactDepth, float contactSpeed, float stiffness, float damper, float linkVelocityAlongSuspensionDirection, float idleForce, float stiffnessForce, float damperForce, float suspensionTotalForce) { }

}

