namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "suspensionSettings", "description", "transformTickData", "linksTickData", "sleepTickData", "wheels", "wheel", "wheelGroundTickData", "wheelLinkTickData", "wheelSuspensionLimitTickData", "wheelLoadTickData"})]
public class HelicopterControllerPreparePhysicsForTickSystem : System<ValueTuple`7<PhysicsBodyId, VehicleSuspensionSettingsModel, HelicopterDescription, VehicleTransformTickDataModel, VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple`5<HelicopterWheelModel, VehicleWheelGroundTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelSuspensionLimitTickDataModel, VehicleWheelLoadTickDataModel>[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public HelicopterControllerPreparePhysicsForTickSystem(PhysicsSceneModel physicsSceneModel) { }

	private float CalculateGroundSearchCastLength(VehicleSuspensionSettingsModel suspensionSettings) { }

	private void CalculateLinksDirection(Span<Single> transformMatrix, VehicleLinksTickDataModel vehicleLinksTickData) { }

	private void CalculateWheelLink(HelicopterWheelModel wheel, Span<Single> transformMatrix, VehicleWheelLinkTickDataModel wheelLinkTickData) { }

	private void CalculateWheelsBoundingBoxAABB(VehicleLinksTickDataModel vehicleLinksTickData, Span<Single> transformMatrix, HelicopterDescription description, float groundSearchCastLength) { }

	private void SetWheelParams(HelicopterWheelModel wheel, HelicopterDescription description, VehicleWheelSuspensionLimitTickDataModel wheelSuspensionLimitTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, VehicleWheelLoadTickDataModel wheelLoadTickData) { }

	protected virtual void Tick(ITick tick) { }

}

