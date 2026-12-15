namespace Game.Battle.CarUpgrades;

public class CarUpgradesHolderRestrictedCellsUpdater : RestrictedCellsModelUpdater
{
	private CarUpgradesSlotModel _hoodSlotsModel; //Field offset: 0x30
	private CarUpgradesHolderTypeDescription _holderType; //Field offset: 0x38

	public CarUpgradesHolderRestrictedCellsUpdater() { }

	protected virtual void Dispose() { }

	protected virtual bool GetIsActive(IInventoryItemModel itemModel) { }

	public CarUpgradesHolderRestrictedCellsUpdater Init(BattleCharacterModel battleCharacterModel, CarUpgradesSlotModel hoodSlotsModel, RestrictedCellsModel restrictedCellsModel, CarUpgradesHolderTypeDescription holderType) { }

}

