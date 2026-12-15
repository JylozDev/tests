namespace Models.References.Car.Upgrades;

[BinarySerializable]
public class TrunkCargoInventoryCarUpgradeDescription : CarUpgradeDescription
{
	[CompilerGenerated]
	private readonly int <AdditionalSlots>k__BackingField; //Field offset: 0x30

	public int AdditionalSlots
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public TrunkCargoInventoryCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, int additionalSlots) { }

	[CompilerGenerated]
	public int get_AdditionalSlots() { }

}

