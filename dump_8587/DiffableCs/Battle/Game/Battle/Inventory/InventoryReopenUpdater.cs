namespace Game.Battle.Inventory;

public class InventoryReopenUpdater : IUpdater
{
	private readonly InventoryDialogModel _inventoryDialogModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public InventoryReopenUpdater(InventoryDialogModel inventoryDialogModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

