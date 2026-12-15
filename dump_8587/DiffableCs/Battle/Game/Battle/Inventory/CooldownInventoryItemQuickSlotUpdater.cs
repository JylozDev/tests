namespace Game.Battle.Inventory;

public class CooldownInventoryItemQuickSlotUpdater : IUpdater
{
	private readonly UsableItemCooldownModel _usableItemCooldownModel; //Field offset: 0x10
	private readonly ThrowableItemCooldownModel _throwableItemCooldownModel; //Field offset: 0x18
	private readonly IInventoryItemModel _inventoryItemModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly CooldownInventoryItemView _view; //Field offset: 0x30
	private readonly IComponentInstantiateContent<CooldownInventoryItemView> _loadedContent; //Field offset: 0x38
	private readonly Transform _viewItemParent; //Field offset: 0x40
	private Nullable<Boolean> _needShowCooldown; //Field offset: 0x48

	public CooldownInventoryItemQuickSlotUpdater(UsableItemCooldownModel usableItemCooldownModel, ThrowableItemCooldownModel throwableItemCooldownModel, IInventoryItemModel inventoryItemModel, INow now, CooldownInventoryItemView view) { }

	public override void Update() { }

}

