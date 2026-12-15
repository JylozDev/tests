namespace ClientCore.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "tickSnapshots", "tickExtrapolations", "subTickSnapshots", "subTickExtrapolations", "subStepSnapshots", "stateTickData", "burnoutTickData", "waterTickData", "steering", "engineTickData", "wheels", null, null, null, null, null, "wheelSuspensionTickData", "wheelGroundTickData", "wheelFrictionTickData"})]
public class CarAnyPredictionSavePhysicsAndTickDataSystem : System<ValueTuple`8<PhysicsBodyId, TimelineSnapshotsData`1<CarTimelineTickData>, TimelineExtrapolationsData`1<CarTimelineTickData>, TimelineSnapshotsData`1<CarTimelineSubTickData>, TimelineExtrapolationsData`1<CarTimelineSubTickData>, PhysicsEntitySubStepSnapshotsModel, CarStateTickDataModel, ValueTuple`5<CarBurnoutTickDataModel, VehicleWaterTickDataModel, CarSteeringModel, VehicleEngineTickDataModel, ValueTuple`3<VehicleWheelSuspensionTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel>[]>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public CarAnyPredictionSavePhysicsAndTickDataSystem(PhysicsSceneModel physicsSceneModel) { }

	private static CarWheelTimelineTickData BuildWheelTimelineTickData(ValueTuple<VehicleWheelSuspensionTickDataModel, VehicleWheelGroundTickDataModel, CarWheelFrictionTickDataModel> wheelTickData) { }

	protected virtual void Tick(ITick tick) { }

}

