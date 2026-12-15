namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "description", "burnoutSettings", "transformTickData", "sleepTickData", "burnoutTickData", "burnout", "burnoutInput", "steering", "steeringSettings", "wheels", "isPartialPrediction", null, null, null, null, null, null, null, null})]
public class CarControllerBurnoutSystem : System<ValueTuple`8<PhysicsBodyId, CarDescription, CarBurnoutSettingsModel, VehicleTransformTickDataModel, VehicleSleepTickDataModel, CarBurnoutTickDataModel, IPrimitiveModel`1<Boolean>, ValueTuple`5<CarBurnoutInputModel, CarSteeringModel, CarSteeringSettingsModel, ValueTuple`3<VehicleWheelGroundTickDataModel, CarWheelBurnoutStateTickDataModel, VehicleWheelLinkTickDataModel>[], Boolean>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly VehicleWheelGroundTickDataModel[] _wheelsGroundTickData; //Field offset: 0x40

	public CarControllerBurnoutSystem(PhysicsSceneModel physicsSceneModel) { }

	private void DisableBurnoutState(IPrimitiveModel<Boolean> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction) { }

	private void EnableBurnoutState(IPrimitiveModel<Boolean> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction, int rotationAxisWheelIndex, int rotationAxisPairWheelIndex) { }

	private float GetCollisionMod(PhysicsBodyId bodyId, Span<Single> bodyTransformMatrix, float steeringAngle, int rotationAxisWheelIndex) { }

	private ReadOnlySpan<VehicleWheelGroundTickDataModel> GetWheelsGroundTickData(ValueTuple<VehicleWheelGroundTickDataModel, CarWheelBurnoutStateTickDataModel, VehicleWheelLinkTickDataModel>[] wheels) { }

	private bool IsCarAvailableToBurnout(ref RigidBodyData body, CarBurnoutSettingsModel burnoutSettings, CarBurnoutTickDataModel burnoutTickData, ReadOnlySpan<VehicleWheelGroundTickDataModel> wheelsGroundTickData) { }

	private bool IsCarVelocitiesAvailableToBurnout(ref RigidBodyData body, CarBurnoutSettingsModel burnoutSettings, CarBurnoutTickDataModel burnoutTickData) { }

	private void SetBurnoutState(IPrimitiveModel<Boolean> burnout, CarBurnoutTickDataModel burnoutTickData, bool isPartialPrediction, bool value, int rotationAxisWheelIndex, int rotationAxisPairWheelIndex) { }

	protected virtual void Tick(ITick tick) { }

}

