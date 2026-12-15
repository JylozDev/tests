namespace Game.Battle.Builder;

public class CargoExchangeWorkbenchAdditionalSlotUpgradeBuilderSlotModel : BuilderSlotModel
{
	private readonly IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> _model; //Field offset: 0x28
	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<CargoExchangeWorkbenchSlotModel> <CargoSlotModels>k__BackingField; //Field offset: 0x38

	public IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoSlotModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public virtual InventoryItemDescription InventoryItemDescription
	{
		 get { } //Length: 186
	}

	public CargoExchangeWorkbenchAdditionalSlotUpgradeBuilderSlotModel(int entityId, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> model, DefenseBlockPublicModel defenseBlockPublicModel, IReadOnlyList<CargoExchangeWorkbenchSlotModel> cargoSlotModels, BuilderSlotViewDescription builderSlotViewDescription) { }

	public virtual bool CheckCooldown(long now) { }

	public virtual bool CheckShowModalOnMove(long now) { }

	public virtual bool CheckType(InventoryItemDescription itemDescription) { }

	[CompilerGenerated]
	public IReadOnlyList<CargoExchangeWorkbenchSlotModel> get_CargoSlotModels() { }

	public virtual InventoryItemDescription get_InventoryItemDescription() { }

	public virtual bool IsBlockedByBreachedObjects(long now) { }

	public virtual bool IsBlockedByLootObjects(long now) { }

	public virtual bool IsBlockedByRaidLock(long now) { }

}

