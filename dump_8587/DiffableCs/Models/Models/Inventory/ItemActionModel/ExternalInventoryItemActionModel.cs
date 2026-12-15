namespace Models.Inventory.ItemActionModel;

public class ExternalInventoryItemActionModel : IItemActionModel
{
	private IInventoryModel _inventoryModel; //Field offset: 0x10
	private IInventorySlotModel _slotModel; //Field offset: 0x18
	private bool _isTakeOnly; //Field offset: 0x20
	private Func<InventoryItemDescription, Boolean> _isItemAllowedFunc; //Field offset: 0x28

	public IInventoryModel InventoryModel
	{
		 get { } //Length: 5
	}

	public override bool IsSlotBusy
	{
		 get { } //Length: 3
	}

	public bool IsTakeOnly
	{
		 get { } //Length: 5
	}

	public IInventorySlotModel SlotModel
	{
		 get { } //Length: 5
	}

	public ExternalInventoryItemActionModel() { }

	public override bool AreEqual(IItemActionModel other) { }

	public override void ChangeAmmo(int ammo) { }

	public override void ChangeStack(int count) { }

	public override bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset) { }

	public override bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet) { }

	public override bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public override bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override bool CheckUnloadAmmo(long now) { }

	public override bool CheckUnset() { }

	public IInventoryModel get_InventoryModel() { }

	public override bool get_IsSlotBusy() { }

	public bool get_IsTakeOnly() { }

	public IInventorySlotModel get_SlotModel() { }

	public bool IsItemAllowed(InventoryItemDescription item) { }

	public override void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints) { }

	public bool TrySet(IInventoryModel inventoryModel, InventorySlotDescription slot, bool isTakeOnly, Func<InventoryItemDescription, Boolean> isItemAllowedFunc) { }

	public override void Unset() { }

}

