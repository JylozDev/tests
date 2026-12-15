namespace Models.Systems;

public class CarControllerWheelGroundCheckSystem : VehicleControllerWheelGroundCheckSystem
{
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x70

	public CarControllerWheelGroundCheckSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel) { }

	protected virtual void DebugLogGroundFound(int entityId, int wheelIndex, VehicleWheelGroundTickDataModel wheelGroundTickData) { }

	protected virtual void DebugLogGroundNotFound(int entityId, int wheelIndex) { }

}

