namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeInterpolationTicksUpdater : UpdaterPoolItem, IUpdater
{
	private GrenadeDrawTsModel _drawTsModel; //Field offset: 0x20
	private TimeModel _time; //Field offset: 0x28
	private TimelineSnapshotsData<GrenadeTimelineData> _snapshots; //Field offset: 0x30
	private TimelineExtrapolationsData<GrenadeTimelineData> _extrapolations; //Field offset: 0x38

	public GrenadeInterpolationTicksUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeInterpolationTicksUpdater Init(GrenadeDrawTsModel drawTsModel, TimeModel time, TimelineSnapshotsData<GrenadeTimelineData> snapshots, TimelineExtrapolationsData<GrenadeTimelineData> extrapolations) { }

	protected virtual void OnUpdate() { }

}

