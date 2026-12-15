namespace Game.Battle.Inventory;

public class InventoryDialogKeyboardInputHandler : IUpdater
{
	private readonly InventoryDialogModel _dialogModel; //Field offset: 0x10
	private readonly IUpdater _updater; //Field offset: 0x18

	public InventoryDialogKeyboardInputHandler(KeyboardMouseInventoryDialogView inventoryDialogView, InputActions inputActions, GlobalModel globalModel, BattleModel battleModel, Camera uiCamera, List<IInventoryItemMoveContext> itemMoveContexts, IInventoryModel inventoryModel, ItemTooltipView tooltipView, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void OnCloseDialog() { }

	public override void Update() { }

}

