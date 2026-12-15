namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "transformTickData", "linksTickData", "wheels", "wheel", "wheelLinkTickData"})]
public class HelicopterControllerPreparePhysicsForSubTickSystem : System<ValueTuple`4<PhysicsBodyId, VehicleTransformTickDataModel, VehicleLinksTickDataModel, ValueTuple`2<HelicopterWheelModel, VehicleWheelLinkTickDataModel>[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public HelicopterControllerPreparePhysicsForSubTickSystem(PhysicsSceneModel physicsSceneModel) { }

	private void CalculateLinksDirection(Span<Single> transformMatrix, VehicleLinksTickDataModel linksTickData) { }

	private void CalculateWheelLink(HelicopterWheelModel wheel, Span<Single> transformMatrix, VehicleWheelLinkTickDataModel wheelLinkTickData) { }

	protected virtual void Tick(ITick tick) { }

}

