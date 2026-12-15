namespace ClientCore.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "tickSnapshots", "tickExtrapolations", "subTickSnapshots", "subTickExtrapolations", "stateTickData", "burnoutTickData", "waterTickData", "engineTickData", "wheels", null, null, null, "wheelSuspensionTickData", "wheelGroundTickData", "wheelFrictionTickData"})]
public class CarAnyPredictionUpdatePhysicsAndTickDataSystem : System<ValueTuple`8<PhysicsBodyId, TimelineSnapshotsData`1<CarTimelineTickData>, TimelineExtrapolationsData`1<CarTimelineTickData>, TimelineSnapshotsData`1<CarTimelineSubTickData>, TimelineExtrapolationsData`1<CarTimelineSubTickData>, CarStateTickDataModel, CarBurnoutTickDataModel, ValueTuple`3<VehicleWaterTickDataModel, VehicleEngineTickDataModel, ValueTuple`3<VehicleWheelSuspensionTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>>
{
	private const float _eps = 1E-08; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarAnyPredictionUpdatePhysicsAndTickDataSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

	private void UpdatePhysicsScene(in CarTimelineTickData timelineTickData, in CarTimelineSubTickData timelineSubTickData, PhysicsBodyId bodyId) { }

	private static void UpdateWheel(in CarWheelTimelineTickData timelineTickData, ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel> wheelTickData) { }

}

