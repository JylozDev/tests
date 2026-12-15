namespace Game.Battle.Inventory;

public class HoodItemActionModel : IItemActionModel
{
	private IInventoryItemModel _itemModel; //Field offset: 0x10
	private CarUpgradeType _slotUpgradeType; //Field offset: 0x18
	private CarUpgradesSlotModel _carUpgradesSlotModel; //Field offset: 0x20

	public override bool IsSlotBusy
	{
		 get { } //Length: 3
	}

	public HoodItemActionModel() { }

	public override bool AreEqual(IItemActionModel other) { }

	public override void ChangeAmmo(int ammo) { }

	public override void ChangeStack(int count) { }

	private bool CheckHoodModelBackpack(InventoryItemDescription takeItem, InventoryItemDescription putItem) { }

	public override bool CheckMoveFrom(int count, out InventoryItemDescription item, out int ammo, out int durability, out int cumulativePoints, out bool isUnset) { }

	public override bool CheckMoveTo(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, IItemActionModel fromModel, out bool isSet) { }

	private bool CheckReduceInventory(CargoInventoryModel cargoInventoryModel, int startSlotIndex) { }

	public override bool CheckSet(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints, out bool isSet) { }

	public override bool CheckSwap(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override bool CheckUnloadAmmo(long now) { }

	public override bool CheckUnset() { }

	public override bool get_IsSlotBusy() { }

	public void Initialize(IInventoryItemModel itemModel, CarUpgradeType slotUpgradeType, CarUpgradesSlotModel carUpgradesSlotModel) { }

	private static bool IsSameType(CarUpgradeType upgradeType, InventoryItemDescription putItem) { }

	public override void Set(long now, InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints) { }

	public override bool TryGetContent(out InventoryItemDescription item, out int count, out int ammo, out int durability, out int cumulativePoints) { }

	public override void Unset() { }

}

