namespace Models.Inventory.ItemActionModel;

public interface IItemActionModel
{

	public bool IsSlotBusy
	{
		 get { } //Length: 0
	}

	public bool AreEqual(IItemActionModel other) { }

	public void ChangeAmmo(int ammo) { }

	public void ChangeStack(int count) { }

	public bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset) { }

	public bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet) { }

	public bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public bool CheckUnloadAmmo(long now) { }

	public bool CheckUnset() { }

	public bool get_IsSlotBusy() { }

	public void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints) { }

	public void Unset() { }

}

