namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "driveInput", "carMoveInput", "controlOwner", "handBrake", "steering", "horn", "transformTickData", null})]
public class CarControllerApplyCarInputByParkingSystem : System<ValueTuple`8<PhysicsBodyId, CarDriveInputModel, IPrimitiveModel`1<CarMoveInputDescription>, CarControlOwnerModel, IPrimitiveModel`1<Boolean>, CarSteeringModel, IPrimitiveModel`1<Boolean>, ValueTuple`1<VehicleTransformTickDataModel>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerApplyCarInputByParkingSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

