namespace Game.Battle.Inventory;

public class ItemSplitUpdater : UpdaterPoolItem, IUpdater
{
	private ModalDialogModel _modalDialogModel; //Field offset: 0x20
	private InputActions _inputActions; //Field offset: 0x28
	private ItemSplitModel _itemSplitModel; //Field offset: 0x30
	private ItemMoveModel _itemMoveModel; //Field offset: 0x38
	private InventorySelectedModel _inventorySelectedModel; //Field offset: 0x40
	private ItemSplitSliderDialogRules _itemSplitSliderDialogRules; //Field offset: 0x48
	private SplitIntention _intention; //Field offset: 0x50
	private InventoryItemDescription _currentItemDescription; //Field offset: 0x58
	private int _itemCount; //Field offset: 0x60

	public ItemSplitUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private int GetMaxModelCount() { }

	public ItemSplitUpdater Init(ModalDialogModel modalDialogModel, InventoryModels inventoryModels, PlayerEntityModel playerEntityModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions) { }

	protected virtual void OnUpdate() { }

}

