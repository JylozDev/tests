namespace Game.Battle.Inventory.Slot;

public class InventoryItemAmmoMaxUpdater : IUpdater
{
	private readonly IInventoryItemModel _model; //Field offset: 0x10
	private readonly IAmmoModel _ammoModel; //Field offset: 0x18
	private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel; //Field offset: 0x20
	private InventoryItemAmmoMaxView _view; //Field offset: 0x28
	private Nullable<Int32> _ammoCount; //Field offset: 0x30
	private Nullable<Int32> _ammoCountMax; //Field offset: 0x38
	private Nullable<Boolean> _isActive; //Field offset: 0x40

	public InventoryItemAmmoMaxUpdater(IInventoryItemModel model, IAmmoModel ammoModel, GroupsInventoryItemsModel groupsInventoryItemsModel, InventoryItemAmmoMaxView view) { }

	public override void Update() { }

}

