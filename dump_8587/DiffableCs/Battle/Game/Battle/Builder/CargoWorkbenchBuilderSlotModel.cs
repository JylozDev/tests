namespace Game.Battle.Builder;

public class CargoWorkbenchBuilderSlotModel : BuilderSlotModel
{
	private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription; //Field offset: 0x28
	private readonly CargoWorkbenchesModel<CargoOpenWorkbenchModel> _cargoOpenWorkbenchesModel; //Field offset: 0x30
	private readonly CargoWorkbenchesModel<CargoExchangeWorkbenchModel> _cargoExchangeWorkbenchesModel; //Field offset: 0x38
	private readonly CargoWorkbenchTypeDescription _typeDescription; //Field offset: 0x40
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x48
	private readonly ExpiringResourceModel _changeFurnitureExpiringResource; //Field offset: 0x50

	public CargoExchangeWorkbenchModel CargoExchangeWorkbenchModel
	{
		 get { } //Length: 93
	}

	public CargoOpenWorkbenchModel CargoOpenWorkbenchModel
	{
		 get { } //Length: 93
	}

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 256
	}

	public bool IsCargoExchangeWorkbench
	{
		 get { } //Length: 93
	}

	public bool IsCargoOpenWorkbench
	{
		 get { } //Length: 93
	}

	public CargoWorkbenchBuilderSlotModel(PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, int entityId, CargoWorkbenchTypeDescription typeDescription, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> cargoExchangeWorkbenchesModel, CargoWorkbenchesModel<CargoOpenWorkbenchModel> cargoOpenWorkbenchesModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription slotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	public CargoExchangeWorkbenchModel get_CargoExchangeWorkbenchModel() { }

	public CargoOpenWorkbenchModel get_CargoOpenWorkbenchModel() { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public bool get_IsCargoExchangeWorkbench() { }

	public bool get_IsCargoOpenWorkbench() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

