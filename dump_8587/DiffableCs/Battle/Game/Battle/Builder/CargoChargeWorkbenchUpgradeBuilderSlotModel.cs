namespace Game.Battle.Builder;

public class CargoChargeWorkbenchUpgradeBuilderSlotModel : BuilderSlotModel
{
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x28
	private readonly CargoChargeWorkbenchSpeedupUpgradeSlotDescription _slot; //Field offset: 0x30
	private readonly CargoChargeWorkbenchSpeedupUpgradeModel _speedupUpgradeModel; //Field offset: 0x38

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 49
	}

	public CargoChargeWorkbenchUpgradeBuilderSlotModel(int entityId, DefenseBlockPublicModel defenseBlockPublicModel, BuilderSlotViewDescription builderSlotViewDescription, CargoChargeWorkbenchSpeedupUpgradeSlotDescription slot, CargoChargeWorkbenchSpeedupUpgradeModel speedupUpgradeModel) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

