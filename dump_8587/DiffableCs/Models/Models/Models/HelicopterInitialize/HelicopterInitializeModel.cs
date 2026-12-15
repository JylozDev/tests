namespace Models.Models.HelicopterInitialize;

public class HelicopterInitializeModel
{
	private readonly HelicopterModel _model; //Field offset: 0x10

	public HelicopterInitializeModel(HelicopterModel model) { }

	private VehicleModel BuildVehicle() { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, in Vector3 pivotPosition, in Quaternion pivotOrientation) { }

	private PhysicsBodyId InitializePhysicsBody(PhysicsSceneModel physicsSceneModel, in Vector3 centerOfMassPosition, in Quaternion centerOfMassOrientation, HelicopterDescription description) { }

}

