namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "transformTickData", "linksTickData", "wheels", "wheelDescription", "wheelLinkTickData"})]
public class CarControllerPreparePhysicsForSubTickSystem : System<ValueTuple`4<PhysicsBodyId, VehicleTransformTickDataModel, VehicleLinksTickDataModel, ValueTuple`2<VehicleWheelDescription, VehicleWheelLinkTickDataModel>[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerPreparePhysicsForSubTickSystem(PhysicsSceneModel physicsSceneModel) { }

	private void CalculateLinksDirection(Span<Single> transformMatrix, VehicleLinksTickDataModel linksTickData) { }

	private void CalculateWheelLink(VehicleWheelDescription wheelDescription, Span<Single> transformMatrix, VehicleWheelLinkTickDataModel wheelLinkTickData) { }

	protected virtual void Tick(ITick tick) { }

}

