namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "transformTickData", "linksTickData", "description", "chassisSettings", "sleepTickData", "wheels", "suspension", "link", "ground", "friction", "load"})]
public class HelicopterControllerChassisSystem : System<ValueTuple`7<PhysicsBodyId, VehicleTransformTickDataModel, VehicleLinksTickDataModel, HelicopterDescription, HelicopterChassisSettingsModel, VehicleSleepTickDataModel, ValueTuple`5<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[]>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly float _invDt; //Field offset: 0x40
	private readonly Single[] _floatData; //Field offset: 0x48

	public HelicopterControllerChassisSystem(PhysicsSceneModel physicsSceneModel, float tickDeltaTime) { }

	private void ApplyFrictionForces(PhysicsBodyId bodyId, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[] wheels) { }

	private void CalculateFrictionForces(PhysicsBodyId bodyId, Span<Single> transformMatrix, VehicleLinksTickDataModel linksTickData, HelicopterDescription description, HelicopterChassisSettingsModel chassisSettings, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[] wheels) { }

	private void CalculateGroundSurface(Span<Single> transformMatrix, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[] wheels) { }

	private bool IsAtLeastOneWheelTouchGround(ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, HelicopterWheelFrictionTickDataModel, VehicleWheelLoadTickDataModel>[] wheels) { }

	protected virtual void Tick(ITick tick) { }

}

