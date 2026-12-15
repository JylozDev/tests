namespace Game.Battle.Inventory.RestrictedCells;

public class BuilderRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
{
	private BuilderSlotsModel _slotsModel; //Field offset: 0x30

	public BuilderRestrictedCellsModelUpdater() { }

	protected virtual void Dispose() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public BuilderRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel, BuilderSlotsModel slotsModel) { }

}

