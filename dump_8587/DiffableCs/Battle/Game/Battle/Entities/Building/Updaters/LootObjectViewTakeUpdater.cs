namespace Game.Battle.Entities.Building.Updaters;

public class LootObjectViewTakeUpdater : UpdaterPoolItem, IStoppedUpdater
{
	private LootObjectView _view; //Field offset: 0x20
	private ILootObjectModel _lootObjectModel; //Field offset: 0x28
	private bool _isTaken; //Field offset: 0x30

	public LootObjectViewTakeUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	public LootObjectViewTakeUpdater Init(LootObjectView view, ILootObjectModel lootObjectModel, Vector3 lootObjectPosition, Quaternion lootObjectOrientation) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

}

