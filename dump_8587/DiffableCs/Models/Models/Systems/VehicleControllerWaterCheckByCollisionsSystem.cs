namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "transform", "drownPointsDescription", "water", "waterTickData", "sleepTickData", "isServerOrFullPrediction"})]
public class VehicleControllerWaterCheckByCollisionsSystem : System<ValueTuple`7<PhysicsBodyId, VehicleTransformModel, VehicleDrownPointsDescription, VehicleWaterModel, VehicleWaterTickDataModel, VehicleSleepTickDataModel, Boolean>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private readonly List<PhysicsBodyId> _touchingBodiesResult; //Field offset: 0x48

	public VehicleControllerWaterCheckByCollisionsSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private VehicleWaterStateDescription CalculateNewState(VehicleWaterStateDescription oldState, Span<Single> transformMatrix, VehicleDrownPointsDescription drownPointsDescription, float waterSurfacePlaneDistance) { }

	private void SetVehicleWaterState(VehicleWaterModel water, VehicleWaterTickDataModel waterTickData, VehicleWaterStateDescription value, bool isServerOrFullPrediction) { }

	protected virtual void Tick(ITick tick) { }

}

