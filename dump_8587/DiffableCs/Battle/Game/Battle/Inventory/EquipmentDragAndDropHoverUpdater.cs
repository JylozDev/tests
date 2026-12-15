namespace Game.Battle.Inventory;

public class EquipmentDragAndDropHoverUpdater : UpdaterPoolItem, IUpdater
{
	private InventoryDragAndDropModel _model; //Field offset: 0x20
	private EquipsUiView _equipsUiView; //Field offset: 0x28
	private EquipItemMoveContext[] _equipItemContexts; //Field offset: 0x30
	private IItemMoveContext _hover; //Field offset: 0x38

	public EquipmentDragAndDropHoverUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public EquipmentDragAndDropHoverUpdater Init(InventoryDragAndDropModel model, EquipsUiView equipsUiView, EquipItemMoveContext[] equipItemContexts) { }

	protected virtual void OnUpdate() { }

}

