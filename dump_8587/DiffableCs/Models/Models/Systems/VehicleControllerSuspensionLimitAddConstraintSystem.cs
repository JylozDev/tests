namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "suspensionSettings", "transformTickData", "linksTickData", "sleepTickData", "wheels", "groundTickData", "linkTickData", "suspensionLimitTickData"})]
public class VehicleControllerSuspensionLimitAddConstraintSystem : System<ValueTuple`6<PhysicsBodyId, VehicleSuspensionSettingsModel, VehicleTransformTickDataModel, VehicleLinksTickDataModel, VehicleSleepTickDataModel, ValueTuple`3<VehicleWheelGroundTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelSuspensionLimitTickDataModel>[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public VehicleControllerSuspensionLimitAddConstraintSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

