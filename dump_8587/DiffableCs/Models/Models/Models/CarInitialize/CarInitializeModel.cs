namespace Models.Models.CarInitialize;

public class CarInitializeModel
{
	private readonly CarModel _model; //Field offset: 0x10

	public CarInitializeModel(CarModel model) { }

	private VehicleModel BuildVehicle() { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, in Vector3 pivotPosition, in Quaternion pivotOrientation) { }

	private PhysicsBodyId InitializePhysicsBody(PhysicsSceneModel physicsSceneModel, in Vector3 centerOfMassPosition, in Quaternion centerOfMassOrientation, CarDescription description) { }

}

