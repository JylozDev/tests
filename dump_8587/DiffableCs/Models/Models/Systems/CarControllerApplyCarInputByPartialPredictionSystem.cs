namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "driveInput", "carMoveInput", "carDescription", "transformTickData", "handBrake", "handBrakeInput", "stateTickData", "burnoutInput", null, null})]
public class CarControllerApplyCarInputByPartialPredictionSystem : System<ValueTuple`8<PhysicsBodyId, CarDriveInputModel, IPrimitiveModel`1<CarMoveInputDescription>, CarDescription, VehicleTransformTickDataModel, IPrimitiveModel`1<Boolean>, CarHandBrakeInputModel, ValueTuple`2<CarStateTickDataModel, CarBurnoutInputModel>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerApplyCarInputByPartialPredictionSystem(PhysicsSceneModel physicsSceneModel) { }

	private void ApplyDriverLastInput(CarDescription carDescription, CarDriveInputModel driveInput, IPrimitiveModel<CarMoveInputDescription> carMoveInput, CarHandBrakeInputModel handBrakeInput, IPrimitiveModel<Boolean> handBrake, CarBurnoutInputModel burnoutInput, float linearVelocityAlongZ) { }

	private void ApplyParkingInput(CarDriveInputModel driveInput, float linearVelocityAlongZ) { }

	protected virtual void Tick(ITick tick) { }

}

