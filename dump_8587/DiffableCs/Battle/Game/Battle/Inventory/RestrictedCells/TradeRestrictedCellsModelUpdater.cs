namespace Game.Battle.Inventory.RestrictedCells;

public class TradeRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
{

	public TradeRestrictedCellsModelUpdater() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public TradeRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel) { }

}

