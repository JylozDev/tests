namespace ClientCore.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bodyId", "snapshots", "extrapolations", "engineTickData", "waterTickData", "wheels"})]
public class HelicopterAnyPredictionUpdatePhysicsAndTickDataSystem : System<ValueTuple`6<PhysicsBodyId, TimelineSnapshotsData`1<HelicopterTimelineData>, TimelineExtrapolationsData`1<HelicopterTimelineData>, VehicleEngineTickDataModel, VehicleWaterTickDataModel, VehicleWheelSuspensionTickDataModel[]>>
{
	private const float _eps = 1E-08; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38

	public HelicopterAnyPredictionUpdatePhysicsAndTickDataSystem(PhysicsSceneModel physicsSceneModel) { }

	protected virtual void Tick(ITick tick) { }

	private void UpdatePhysicsScene(in HelicopterTimelineData timelineData, PhysicsBodyId bodyId) { }

}

