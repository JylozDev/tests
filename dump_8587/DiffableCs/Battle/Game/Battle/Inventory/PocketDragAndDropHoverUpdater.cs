namespace Game.Battle.Inventory;

public class PocketDragAndDropHoverUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _model; //Field offset: 0x20
	private PocketsUiView _pocketsUiView; //Field offset: 0x28
	private PocketItemMoveContext[] _pocketsContexts; //Field offset: 0x30
	private IItemMoveContext _hover; //Field offset: 0x38

	public PocketDragAndDropHoverUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PocketDragAndDropHoverUpdater Init(InventoryDragAndDropModel model, PocketsUiView pocketsUiView, PocketItemMoveContext[] pocketsContexts) { }

	protected virtual void OnUpdate() { }

}

