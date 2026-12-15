namespace Game.Battle.Builder;

public class CargoOpenWorkbenchAdditionalSlotUpgradeBuilderSlotModel : BuilderSlotModel
{
	private readonly IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> _model; //Field offset: 0x28
	private readonly CargoOpenWorkbenchAdditionalSlotUpgradeDescription _typeDescription; //Field offset: 0x30
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x38

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 197
	}

	public CargoOpenWorkbenchAdditionalSlotUpgradeBuilderSlotModel(int entityId, IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> model, CargoOpenWorkbenchAdditionalSlotUpgradeDescription typeDescription, DefenseBlockPublicModel defenseBlockPublicModel, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

