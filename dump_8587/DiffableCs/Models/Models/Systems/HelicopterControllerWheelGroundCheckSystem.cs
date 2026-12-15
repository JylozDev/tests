namespace Models.Systems;

public class HelicopterControllerWheelGroundCheckSystem : VehicleControllerWheelGroundCheckSystem
{
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x70

	public HelicopterControllerWheelGroundCheckSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void DebugLogGroundFound(int entityId, int wheelIndex, VehicleWheelGroundTickDataModel wheelGroundTickData) { }

	protected virtual void DebugLogGroundNotFound(int entityId, int wheelIndex) { }

}

