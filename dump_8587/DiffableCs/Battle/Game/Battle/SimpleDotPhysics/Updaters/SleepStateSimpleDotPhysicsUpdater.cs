namespace Game.Battle.SimpleDotPhysics.Updaters;

public class SleepStateSimpleDotPhysicsUpdater : UpdaterPoolItem, IUpdater
{
	private const float _eps = 1E-06; //Field offset: 0x0
	private SleepStateSimpleDotPhysicsModel _sleepState; //Field offset: 0x20
	private IPositionModel _position; //Field offset: 0x28

	public SleepStateSimpleDotPhysicsUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SleepStateSimpleDotPhysicsUpdater Init(SleepStateSimpleDotPhysicsModel sleepState, IPositionModel position) { }

	protected virtual void OnUpdate() { }

}

