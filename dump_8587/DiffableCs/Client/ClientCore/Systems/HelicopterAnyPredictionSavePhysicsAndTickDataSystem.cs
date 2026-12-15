namespace ClientCore.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "snapshots", "extrapolations", "subStepSnapshots", "thrustInput", "engineTickData", "waterTickData", "wheels", null})]
public class HelicopterAnyPredictionSavePhysicsAndTickDataSystem : System<ValueTuple`8<PhysicsBodyId, TimelineSnapshotsData`1<HelicopterTimelineData>, TimelineExtrapolationsData`1<HelicopterTimelineData>, PhysicsEntitySubStepSnapshotsModel, HelicopterThrustInputModel, VehicleEngineTickDataModel, VehicleWaterTickDataModel, ValueTuple`1<VehicleWheelSuspensionTickDataModel[]>>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public HelicopterAnyPredictionSavePhysicsAndTickDataSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

}

