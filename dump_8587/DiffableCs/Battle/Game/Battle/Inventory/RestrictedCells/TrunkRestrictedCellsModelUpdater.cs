namespace Game.Battle.Inventory.RestrictedCells;

public class TrunkRestrictedCellsModelUpdater : RestrictedCellsModelUpdater
{
	private TrunkDialogView _trunkUIView; //Field offset: 0x30

	public TrunkRestrictedCellsModelUpdater() { }

	protected virtual void Dispose() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public TrunkRestrictedCellsModelUpdater Init(BattleCharacterModel battleCharacterModel, RestrictedCellsModel restrictedCellsModel, TrunkDialogView trunkUIView) { }

}

