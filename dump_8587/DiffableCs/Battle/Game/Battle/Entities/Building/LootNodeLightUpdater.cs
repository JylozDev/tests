namespace Game.Battle.Entities.Building;

public class LootNodeLightUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private LootNodeModel _lootNodeModel; //Field offset: 0x20
	private LightedView _lightedView; //Field offset: 0x28
	private bool _isEmpty; //Field offset: 0x30

	public LootNodeLightUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootNodeLightUpdater Init(LootNodeModel lootNodeModel, LightedView lightedView) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

