namespace Game.Battle.Builder;

public class CargoProductionWorkbenchResultWeightsUpgradeBuilderSlotModel : BuilderSlotModel
{
	private readonly CargoProductionWorkbenchResultWeightsUpgradeSlotDescription _upgradeSlot; //Field offset: 0x28
	private readonly IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription> _upgrade; //Field offset: 0x30
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x38

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 186
	}

	public CargoProductionWorkbenchResultWeightsUpgradeBuilderSlotModel(int entityId, CargoProductionWorkbenchResultWeightsUpgradeSlotDescription upgradeSlot, BuilderSlotViewDescription builderSlotViewDescription, IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription> upgrade, DefenseBlockPublicModel defenseBlockPublicModel) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

