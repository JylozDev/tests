namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "tireFrictionSettings", "linksTickData", "sleepTickData", "wheels", "wheelGroundTickData", "wheelLinkTickData", "wheelFrictionTickData"})]
public class CarControllerApplyFrictionSystem : System<ValueTuple`5<PhysicsBodyId, CarTireFrictionSettingsModel, VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple`3<VehicleWheelGroundTickDataModel, VehicleWheelLinkTickDataModel, CarWheelFrictionTickDataModel>[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerApplyFrictionSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

