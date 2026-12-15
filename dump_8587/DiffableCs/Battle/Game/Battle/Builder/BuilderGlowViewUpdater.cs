namespace Game.Battle.Builder;

public class BuilderGlowViewUpdater : UpdaterPoolItem, IUpdater
{
	private BuilderSlotView _view; //Field offset: 0x20
	private BuilderSlotModel _slotModel; //Field offset: 0x28
	private InventoryDragAndDropModel _dragAndDropModel; //Field offset: 0x30

	public BuilderGlowViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public BuilderGlowViewUpdater Init(BuilderSlotView view, BuilderSlotModel slotModel, InventoryDragAndDropModel dragAndDropModel) { }

	protected virtual void OnUpdate() { }

}

