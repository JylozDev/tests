namespace Models.References.Car.Settings;

[BinarySerializable]
public class CarUpgradeConfig
{
	[CompilerGenerated]
	private readonly int <MaxAdditionalTrunkCargoSlots>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxAdditionalTrunkInventoryLines>k__BackingField; //Field offset: 0x14

	public int MaxAdditionalTrunkCargoSlots
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxAdditionalTrunkInventoryLines
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CarUpgradeConfig(int maxAdditionalTrunkCargoSlots, int maxAdditionalTrunkInventoryLines) { }

	[CompilerGenerated]
	public int get_MaxAdditionalTrunkCargoSlots() { }

	[CompilerGenerated]
	public int get_MaxAdditionalTrunkInventoryLines() { }

}

