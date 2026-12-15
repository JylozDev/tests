namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeDataInterpolationUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeDataInterpolationModel _interpolationModel; //Field offset: 0x20
	private GrenadeDescription _grenadeDescription; //Field offset: 0x28
	private GrenadeTransformModel _serverTransform; //Field offset: 0x30
	private VelocityModel _serverSourceVelocity; //Field offset: 0x38
	private IPrimitiveModel<Int64> _serverSourceTs; //Field offset: 0x40
	private GrenadeFlyPhysicsModel _serverFlyPhysics; //Field offset: 0x48
	private GrenadeTriggerModel _serverTrigger; //Field offset: 0x50
	private TimelineSnapshotsData<GrenadeTimelineData> _snapshots; //Field offset: 0x58
	private TimelineExtrapolationsData<GrenadeTimelineData> _extrapolations; //Field offset: 0x60
	private GrenadeDrawTsModel _drawTsModel; //Field offset: 0x68

	public GrenadeDataInterpolationUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeDataInterpolationUpdater Init(GrenadeDataInterpolationModel interpolationModel, GrenadeDescription grenadeDescription, GrenadeTransformModel serverTransform, VelocityModel serverSourceVelocity, IPrimitiveModel<Int64> serverSourceTs, GrenadeFlyPhysicsModel serverFlyPhysics, GrenadeTriggerModel serverTrigger, TimelineSnapshotsData<GrenadeTimelineData> snapshots, TimelineExtrapolationsData<GrenadeTimelineData> extrapolations, GrenadeDrawTsModel drawTsModel) { }

	protected virtual void OnUpdate() { }

}

