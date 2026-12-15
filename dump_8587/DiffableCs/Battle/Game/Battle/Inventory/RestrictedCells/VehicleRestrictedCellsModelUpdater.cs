namespace Game.Battle.Inventory.RestrictedCells;

public class VehicleRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
{
	private Func<IInventoryItemModel, Boolean> _isValidItem; //Field offset: 0x30

	public VehicleRestrictedCellsModelUpdater() { }

	protected virtual void Dispose() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public VehicleRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel, Func<IInventoryItemModel, Boolean> isValidItem) { }

}

