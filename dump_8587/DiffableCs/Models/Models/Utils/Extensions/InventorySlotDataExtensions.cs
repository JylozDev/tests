namespace Models.Utils.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class InventorySlotDataExtensions
{

	[Extension]
	public static void SetDurability(InventorySlotData data, int durability) { }

	[Extension]
	public static void SetItem(InventorySlotData data, InventoryItemDescription item) { }

	[Extension]
	public static void SetPayload(InventorySlotData data, int payload) { }

}

