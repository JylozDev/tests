namespace Game.Battle.Buyer;

public class BuyerRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
{
	private Func<InventoryItemDescription, Boolean> _isItemAllowed; //Field offset: 0x30

	public BuyerRestrictedCellsModelUpdater() { }

	protected virtual void Dispose() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public BuyerRestrictedCellsModelUpdater Init(WorldEntitiesModel worldEntitiesModel, BattleCharacterModel battleCharacterModel, CurrentInventoryModel buyerInventory, RestrictedCellsModel restrictedCellsModel) { }

}

