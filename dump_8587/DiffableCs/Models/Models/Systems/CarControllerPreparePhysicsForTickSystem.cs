namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "suspensionSettings", "description", "tireFrictionSettings", "upgradesSettings", "upgradesSlots", "transformTickData", "linksTickData", "sleepTickData", "wheels", null, null, null, "wheelDescription", "wheelGroundTickData", "wheelLoadTickData", "wheelLinkTickData", "wheelSuspensionLimitTickData", "wheelFrictionTickData"})]
public class CarControllerPreparePhysicsForTickSystem : System<ValueTuple`8<PhysicsBodyId, VehicleSuspensionSettingsModel, CarDescription, CarTireFrictionSettingsModel, CarUpgradesSettingsModel, CarUpgradesSlotsModel, VehicleTransformTickDataModel, ValueTuple`3<VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple`6<VehicleWheelDescription, VehicleWheelGroundTickDataModel, VehicleWheelLoadTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelSuspensionLimitTickDataModel, CarWheelFrictionTickDataModel>[]>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerPreparePhysicsForTickSystem(PhysicsSceneModel physicsSceneModel) { }

	private float CalculateGroundSearchCastLength(VehicleSuspensionSettingsModel suspensionSettings) { }

	private void CalculateLinksDirection(Span<Single> transformMatrix, VehicleLinksTickDataModel linksTickData) { }

	private void CalculateWheelLink(VehicleWheelDescription wheelDescription, Span<Single> transformMatrix, VehicleWheelLinkTickDataModel wheelLinkTickData) { }

	private void CalculateWheelsBoundingBoxAABB(VehicleLinksTickDataModel vehicleLinksTickData, Span<Single> transformMatrix, CarDescription description, float groundSearchCastLength) { }

	private void SetWheelParams(VehicleWheelDescription wheelDescription, CarDescription description, CarTireFrictionSettingsModel tireFrictionSettings, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots, VehicleWheelLoadTickDataModel wheelLoadTickData, VehicleWheelSuspensionLimitTickDataModel wheelSuspensionLimitTickData, VehicleWheelGroundTickDataModel wheelGroundTickData, CarWheelFrictionTickDataModel wheelFrictionTickData) { }

	protected virtual void Tick(ITick tick) { }

}

