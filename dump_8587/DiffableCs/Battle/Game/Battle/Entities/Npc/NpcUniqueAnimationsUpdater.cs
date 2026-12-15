namespace Game.Battle.Entities.Npc;

public class NpcUniqueAnimationsUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private NpcUniqueAnimatorView _animatorView; //Field offset: 0x20
	private float _resetSeriesTime; //Field offset: 0x28
	private float _shootActionTime; //Field offset: 0x2C

	public NpcUniqueAnimationsUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public NpcUniqueAnimationsUpdater Init(NpcUniqueAnimatorView animatorView) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

