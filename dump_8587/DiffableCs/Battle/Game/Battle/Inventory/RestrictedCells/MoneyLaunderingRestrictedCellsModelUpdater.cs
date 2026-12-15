namespace Game.Battle.Inventory.RestrictedCells;

public class MoneyLaunderingRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
{

	public MoneyLaunderingRestrictedCellsModelUpdater() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public MoneyLaunderingRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel) { }

}

