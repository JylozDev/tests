namespace Game.Battle.Builder;

public class CargoExchangeWorkbenchSpeedupUpgradeBuilderSlotModel : BuilderSlotModel
{
	private readonly IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> _model; //Field offset: 0x28
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x30

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 186
	}

	public CargoExchangeWorkbenchSpeedupUpgradeBuilderSlotModel(int entityId, IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription> model, DefenseBlockPublicModel defenseBlockPublicModel, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

