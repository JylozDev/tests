namespace Game.Battle.Entities.Building;

public class LootNodeStateUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private LootNodeView _view; //Field offset: 0x20
	private LootNodeModel _lootNode; //Field offset: 0x28
	private int _small; //Field offset: 0x30
	private int _half; //Field offset: 0x34

	public LootNodeStateUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	private LootNodeState GetState() { }

	public LootNodeStateUpdater Init(LootNodeView view, LootNodeModel lootNode) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

