namespace Models.References.Inventory;

[BinarySerializable]
public class InventorySlotDescription : MyEnumItem
{
	private static readonly List<InventorySlotDescription> _slots; //Field offset: 0x0

	private static InventorySlotDescription() { }

	public InventorySlotDescription(string id, int index) { }

	public static InventorySlotDescription Get(int index) { }

}

