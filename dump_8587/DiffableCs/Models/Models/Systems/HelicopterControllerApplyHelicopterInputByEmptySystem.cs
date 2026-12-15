namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"controlOwner", "thrustInput", "tiltInput", "rotationInput"})]
public class HelicopterControllerApplyHelicopterInputByEmptySystem : System<ValueTuple`4<HelicopterControlOwnerModel, HelicopterThrustInputModel, HelicopterTiltInputModel, HelicopterRotationInputModel>>
{

	public HelicopterControllerApplyHelicopterInputByEmptySystem() { }

	protected virtual void Tick(ITick tick) { }

}

