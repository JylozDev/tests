namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "transformTickData", "stateTickData", "engine", "description", "handlingSettings", "thrustInput", "tiltInput", "rotationInput", "sleepTickData", null, null, null})]
public class HelicopterControllerHandlingSystem : System<ValueTuple`8<PhysicsBodyId, VehicleTransformTickDataModel, HelicopterStateTickDataModel, VehicleEngineModel, HelicopterDescription, HelicopterHandlingSettingsModel, HelicopterThrustInputModel, ValueTuple`3<HelicopterTiltInputModel, HelicopterRotationInputModel, VehicleSleepTickDataModel>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public HelicopterControllerHandlingSystem(PhysicsSceneModel physicsSceneModel) { }

	private void ApplyAngularResistance(HelicopterHandlingSettingsModel handlingSettings, Span<Single> transformMatrix, ref RigidBodyData body, HelicopterHandlingState handlingState) { }

	private void ApplyLinearDamping(ref RigidBodyData body, HelicopterHandlingSettingsModel handlingSettings) { }

	private void ApplyRotationForces(HelicopterHandlingSettingsModel handlingSettings, HelicopterRotationInputModel rotationInput, Span<Single> transformMatrix, PhysicsBodyId bodyId, ref RigidBodyData body, HelicopterHandlingState handlingState) { }

	private void ApplyThrustForces(long now, VehicleEngineModel engine, HelicopterHandlingSettingsModel handlingSettings, HelicopterDescription description, Span<Single> transformMatrix, HelicopterThrustInputModel thrustInput, PhysicsBodyId bodyId, ref RigidBodyData body, HelicopterHandlingState handlingState) { }

	private void ApplyTiltForces(HelicopterHandlingSettingsModel handlingSettings, HelicopterTiltInputModel tiltInput, Span<Single> transformMatrix, PhysicsBodyId bodyId, HelicopterHandlingState handlingState) { }

	private Vector3 CalculateCruiseAcceleration(long now, VehicleEngineModel engine, HelicopterHandlingSettingsModel handlingSettings, HelicopterDescription description, Span<Single> transformMatrix, HelicopterHandlingState handlingState) { }

	private Vector3 CalculateThrustAcceleration(HelicopterThrustInputModel thrustInput, HelicopterHandlingSettingsModel handlingSettings, HelicopterDescription description, Span<Single> transformMatrix, ref RigidBodyData body, HelicopterHandlingState handlingState) { }

	private float CalculateThrustAccelerationModifierByMaxVerticalVelocities(float thrust, Span<Single> transformMatrix, ref RigidBodyData body, HelicopterHandlingSettingsModel handlingSettings) { }

	private float CalculateThrustModifierByHeight(Span<Single> transformMatrix, HelicopterHandlingSettingsModel handlingSettings) { }

	protected virtual void Tick(ITick tick) { }

}

