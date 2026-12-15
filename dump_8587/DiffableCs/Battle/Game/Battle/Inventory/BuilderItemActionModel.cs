namespace Game.Battle.Inventory;

public class BuilderItemActionModel : IItemActionModel
{
	private BuilderSlotModel _slotModel; //Field offset: 0x10

	public override bool IsSlotBusy
	{
		 get { } //Length: 3
	}

	public BuilderItemActionModel() { }

	public override bool AreEqual(IItemActionModel other) { }

	public override void ChangeAmmo(int ammo) { }

	public override void ChangeStack(int count) { }

	public override bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset) { }

	public override bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet) { }

	public override bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public override bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override bool CheckUnloadAmmo(long now) { }

	public override bool CheckUnset() { }

	public override bool get_IsSlotBusy() { }

	public override void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public void SetModel(BuilderSlotModel slotModel) { }

	public override bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints) { }

	public override void Unset() { }

}

