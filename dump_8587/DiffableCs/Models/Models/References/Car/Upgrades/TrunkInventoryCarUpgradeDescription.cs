namespace Models.References.Car.Upgrades;

[BinarySerializable]
public class TrunkInventoryCarUpgradeDescription : CarUpgradeDescription
{
	[CompilerGenerated]
	private readonly int <AdditionalLines>k__BackingField; //Field offset: 0x30

	public int AdditionalLines
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public TrunkInventoryCarUpgradeDescription(string id, int index, Func<InventoryItemDescription> itemFunc, int additionalLines) { }

	[CompilerGenerated]
	public int get_AdditionalLines() { }

}

