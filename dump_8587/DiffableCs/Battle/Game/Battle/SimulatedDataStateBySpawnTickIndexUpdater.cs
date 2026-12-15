namespace Game.Battle;

public class SimulatedDataStateBySpawnTickIndexUpdater : UpdaterPoolItem, IUpdater
{
	private EntityDataStateModel _entityDataState; //Field offset: 0x20
	private IPrimitiveModel<Int32> _spawnTickIndex; //Field offset: 0x28
	private TimeModel _time; //Field offset: 0x30

	public SimulatedDataStateBySpawnTickIndexUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SimulatedDataStateBySpawnTickIndexUpdater Init(EntityDataStateModel entityDataState, IPrimitiveModel<Int32> spawnTickIndex, TimeModel time) { }

	protected virtual void OnUpdate() { }

}

