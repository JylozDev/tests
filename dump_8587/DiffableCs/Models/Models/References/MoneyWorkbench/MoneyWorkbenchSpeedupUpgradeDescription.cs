namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <DirtyCashPerPeriodModifier>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x28

	public float DirtyCashPerPeriodModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MoneyWorkbenchSpeedupUpgradeDescription(string id, int index, float dirtyCashPerPeriodModifier, Func<InventoryItemDescription> itemFunc) { }

	[CompilerGenerated]
	public float get_DirtyCashPerPeriodModifier() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	public InventoryItemDescription GetItem() { }

}

