namespace Game.Battle.Inventory.RestrictedCells;

public class CollectionTableRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
{
	private GatherSettlementCollectionsModel _gatherSettlementCollectionsModel; //Field offset: 0x30

	public CollectionTableRestrictedCellsModelUpdater() { }

	protected virtual void Dispose() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public CollectionTableRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel, GatherSettlementCollectionsModel gatherSettlementCollectionsModel) { }

}

