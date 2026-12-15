namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "transformTickData", "stateTickData", "driveInput", "carDescription", "upgradesSettings", "upgradesSlots"})]
public class CarControllerMovementStateSystem : System<ValueTuple`7<PhysicsBodyId, VehicleTransformTickDataModel, CarStateTickDataModel, CarDriveInputModel, CarDescription, CarUpgradesSettingsModel, CarUpgradesSlotsModel>>
{
	private const float _driftingEps = 0,001; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerMovementStateSystem(PhysicsSceneModel physicsSceneModel) { }

	private static string BuildLogForNotFiniteLinearVelocityAlongZ(CarDescription carDescription, Span<Single> transformMatrix, in RigidBodyData body, float linearVelocityAlongZ) { }

	private float GetMaxLinearVelocityAlongZ(float linearVelocityAlongZ, float forwardMaxVelocity, float backwardMaxVelocity) { }

	private float GetSignedMaxLinearVelocityAlongZ(CarDriveInputModel driveInput, float linearVelocityAlongZ, float forwardMaxVelocity, float backwardMaxVelocity) { }

	protected virtual void Tick(ITick tick) { }

}

