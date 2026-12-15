namespace Game.Battle.Entities.Building.Updaters;

public class LootObjectViewLightedUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private LightedView _view; //Field offset: 0x20
	private ILootObjectModel _lootObjectModel; //Field offset: 0x28
	private bool _isTaken; //Field offset: 0x30

	public LootObjectViewLightedUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootObjectViewLightedUpdater Init(ILootObjectModel lootObjectModel, LightedView view) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

