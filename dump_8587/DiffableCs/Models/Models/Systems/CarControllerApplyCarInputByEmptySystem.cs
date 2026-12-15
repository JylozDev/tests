namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"controlOwner", "handBrake", "carMoveInput", "driveInput", "steering", "horn"})]
public class CarControllerApplyCarInputByEmptySystem : System<ValueTuple`6<CarControlOwnerModel, IPrimitiveModel`1<Boolean>, IPrimitiveModel`1<CarMoveInputDescription>, CarDriveInputModel, CarSteeringModel, IPrimitiveModel`1<Boolean>>>
{

	public CarControllerApplyCarInputByEmptySystem() { }

	protected virtual void Tick(ITick tick) { }

}

