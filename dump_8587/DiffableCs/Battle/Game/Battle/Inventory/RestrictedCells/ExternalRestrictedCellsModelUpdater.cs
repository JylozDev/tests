namespace Game.Battle.Inventory.RestrictedCells;

public class ExternalRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
{
	private WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x30
	private CurrentInventoryModel _currentInventoryModel; //Field offset: 0x38
	private Func<InventoryItemDescription, Boolean> _isItemAllowed; //Field offset: 0x40

	public ExternalRestrictedCellsModelUpdater() { }

	protected virtual void Dispose() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public ExternalRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, WorldEntitiesModel worldEntitiesModel, RestrictedCellsModel restrictedCellsModel, CurrentInventoryModel currentInventoryModel) { }

}

