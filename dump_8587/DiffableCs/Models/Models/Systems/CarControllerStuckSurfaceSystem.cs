namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "carStateTickData", "isStuckInSurfaceModel", "sleepTickData", "wheels", "isPartialPrediction"})]
public class CarControllerStuckSurfaceSystem : System<ValueTuple`6<PhysicsBodyId, CarStateTickDataModel, IPrimitiveModel`1<Boolean>, VehicleSleepTickDataModel, VehicleWheelGroundTickDataModel[], Boolean>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarControllerStuckSurfaceSystem(PhysicsSceneModel physicsSceneModel) { }

	private void ChangeStuckInSurfaceState(IPrimitiveModel<Boolean> isStuckInSurfaceModel, CarStateTickDataModel carStateTickData, bool isPartialPrediction, bool value) { }

	private bool IsAtLeastOneWheelTouchGroundWithStuckSurfaceType(VehicleWheelGroundTickDataModel[] wheels) { }

	private void LimitVelocityByStuckSurface(ref RigidBodyData body) { }

	private void NotStuckInSurfaceStateHandle(ref RigidBodyData body, IPrimitiveModel<Boolean> isStuckInSurfaceModel, CarStateTickDataModel carStateTickData, VehicleWheelGroundTickDataModel[] wheels, bool isPartialPrediction) { }

	private void SlowDownByStuckSurface(ref RigidBodyData body) { }

	private void StuckInSurfaceStateHandle(ref RigidBodyData body, IPrimitiveModel<Boolean> isStuckInSurfaceModel, CarStateTickDataModel carStateTickData, VehicleWheelGroundTickDataModel[] wheels, bool isPartialPrediction) { }

	protected virtual void Tick(ITick tick) { }

}

