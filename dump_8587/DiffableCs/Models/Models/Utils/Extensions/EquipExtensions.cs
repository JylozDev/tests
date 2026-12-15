namespace Models.Utils.Extensions;

[Extension]
public static class EquipExtensions
{

	[Extension]
	public static bool TryFindEquipSlot(IEquipSlotsModel equipSlotsModel, InventoryItemDescription item, PickupLootResult pickupLootResult) { }

	[Extension]
	public static bool ValidateItem(EquipSlotDescription equipSlot, InventoryItemDescription item) { }

}

