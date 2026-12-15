namespace Game.Battle.Inventory;

public class CachedItemActionModel
{
	private readonly BattleCharacterModel _model; //Field offset: 0x10
	private readonly ObjectPool<InventoryItemActionModel> _inventoryPool; //Field offset: 0x18
	private readonly ObjectPool<EquipItemActionModel> _equipPool; //Field offset: 0x20
	private readonly ObjectPool<PocketItemActionModel> _pocketPool; //Field offset: 0x28
	private readonly ObjectPool<ExternalInventoryItemActionModel> _externalInventoryPool; //Field offset: 0x30
	private readonly ObjectPool<BuilderItemActionModel> _builderItemActionModel; //Field offset: 0x38
	private readonly ObjectPool<HoodItemActionModel> _hoodItemActionModel; //Field offset: 0x40
	private readonly ObjectPool<VehicleBenchItemActionModel> _vehicleItemActionModel; //Field offset: 0x48
	private readonly ObjectPool<CopSalaryItemActionModel> _copSalaryItemActionModel; //Field offset: 0x50
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x58
	private readonly InventoryModels _inventoryModels; //Field offset: 0x60

	public CachedItemActionModel(BattleCharacterModel model, WorldEntitiesModel worldEntitiesModel, InventoryModels inventoryModels) { }

	private static BuilderItemActionModel CreateBuilderItemActionModel() { }

	private static CopSalaryItemActionModel CreateCopSalaryItemActionModel() { }

	private static EquipItemActionModel CreateEquipItemActionModel() { }

	private static ExternalInventoryItemActionModel CreateExternalInventoryItemActionModel() { }

	private static HoodItemActionModel CreateHoodItemActionModel() { }

	private static InventoryItemActionModel CreateInventoryItemActionModel() { }

	private static PocketItemActionModel CreatePocketItemActionModel() { }

	private static VehicleBenchItemActionModel CreateVehicleBenchItemActionModel() { }

	public void Release(IItemActionModel model) { }

	public void Release(IItemActionModel[] models) { }

	public bool TryGetItemActionModel(IItemMoveContext itemMoveContext, out IItemActionModel model) { }

	public bool TryGetItemActionModel(IItemMoveContext fromContext, out IItemActionModel fromModel, IItemMoveContext toContext, out IItemActionModel toModel) { }

	public bool TryGetItemActionModel(IItemMoveContext firstFromContext, out IItemActionModel firstFromModel, IItemMoveContext firstToContext, out IItemActionModel firstToModel, IItemMoveContext secondFromContext, out IItemActionModel secondFromModel) { }

}

