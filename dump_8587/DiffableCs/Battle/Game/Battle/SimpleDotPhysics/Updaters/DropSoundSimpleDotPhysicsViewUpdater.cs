namespace Game.Battle.SimpleDotPhysics.Updaters;

public class DropSoundSimpleDotPhysicsViewUpdater : UpdaterPoolItem, IUpdater
{
	private SleepStateSimpleDotPhysicsModel _sleepState; //Field offset: 0x20
	private SoundEmitter _soundEmitter; //Field offset: 0x28
	private Vector3 _parentPosition; //Field offset: 0x30
	private Event _dropEvent; //Field offset: 0x40

	public DropSoundSimpleDotPhysicsViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public DropSoundSimpleDotPhysicsViewUpdater Init(SleepStateSimpleDotPhysicsModel sleepState, SoundEmitter soundEmitter, Vector3 parentPosition, Event dropEvent) { }

	protected virtual void OnUpdate() { }

}

