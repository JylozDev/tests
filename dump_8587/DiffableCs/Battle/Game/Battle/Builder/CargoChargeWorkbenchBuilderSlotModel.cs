namespace Game.Battle.Builder;

public class CargoChargeWorkbenchBuilderSlotModel : BuilderSlotModel
{
	private readonly PlotBuildingCargoChargeWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription; //Field offset: 0x28
	private readonly CargoChargeWorkbenchTypeDescription _cargoChargeWorkbenchTypeDescription; //Field offset: 0x30
	private readonly CargoChargeWorkbenchesModel _cargoChargeWorkbenchesModel; //Field offset: 0x38
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x40
	private readonly ExpiringResourceModel _changeFurnitureExpiringResource; //Field offset: 0x48

	public CargoChargeWorkbenchModel CargoChargeWorkbenchModel
	{
		 get { } //Length: 81
	}

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 134
	}

	public CargoChargeWorkbenchBuilderSlotModel(PlotBuildingCargoChargeWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, CargoChargeWorkbenchTypeDescription cargoChargeWorkbenchTypeDescription, int entityId, CargoChargeWorkbenchesModel cargoChargeWorkbenchesModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public CargoChargeWorkbenchModel get_CargoChargeWorkbenchModel() { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

