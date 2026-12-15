namespace Game.Battle.Builder;

public class CargoProductionWorkbenchBuilderSlotModel : BuilderSlotModel
{
	private readonly CargoProductionWorkbenchSlotDescription _slot; //Field offset: 0x28
	private readonly Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> _model; //Field offset: 0x30
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x38
	private readonly ExpiringResourceModel _changeFurnitureExpiringResource; //Field offset: 0x40

	public CargoProductionWorkbenchModel CargoProductionWorkbenchModel
	{
		 get { } //Length: 72
	}

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 125
	}

	public CargoProductionWorkbenchBuilderSlotModel(CargoProductionWorkbenchSlotDescription slot, int entityId, Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> model, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public CargoProductionWorkbenchModel get_CargoProductionWorkbenchModel() { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

