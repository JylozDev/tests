namespace Models.References.CargoInventory;

[BinarySerializable]
public class CargoInventoryDescription
{
	[CompilerGenerated]
	private readonly ReadOnlyEnum<CargoInventorySlotDescription> <Slots>k__BackingField; //Field offset: 0x10

	public ReadOnlyEnum<CargoInventorySlotDescription> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryDescription(ReadOnlyEnum<CargoInventorySlotDescription> slots) { }

	[CompilerGenerated]
	public ReadOnlyEnum<CargoInventorySlotDescription> get_Slots() { }

}

