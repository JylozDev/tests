namespace Models.References.CargoInventory;

[BinarySerializable]
public class CargoInventorySlotDescription : MyEnumItem
{
	private static readonly List<CargoInventorySlotDescription> _slots; //Field offset: 0x0

	private static CargoInventorySlotDescription() { }

	public CargoInventorySlotDescription(string id, int index) { }

	public static CargoInventorySlotDescription Get(int index) { }

}

