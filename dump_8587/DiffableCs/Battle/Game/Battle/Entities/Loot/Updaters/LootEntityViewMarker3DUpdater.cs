namespace Game.Battle.Entities.Loot.Updaters;

public class LootEntityViewMarker3DUpdater : UpdaterPoolItem, IUpdater
{
	private Transform _markerParent; //Field offset: 0x20
	private Marker3DHoverTimerModel _markerModel; //Field offset: 0x28
	private Markers3DModel _markers3DModel; //Field offset: 0x30

	public LootEntityViewMarker3DUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootEntityViewMarker3DUpdater Init(int spawnTickIndex, Transform markerParent, Markers3DModel markers3DModel, TimeModel timeModel, HashSet<Collider> colliders, long removeDelay) { }

	protected virtual void OnUpdate() { }

}

