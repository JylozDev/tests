namespace Models.References.CryptoFarm;

[BinarySerializable]
public class CryptoWorkbenchSpeedupUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <SpeedupModifier>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x28

	public InventoryItemDescription Item
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SpeedupModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public CryptoWorkbenchSpeedupUpgradeDescription(string id, int index, float speedupModifier, Func<InventoryItemDescription> itemFunc) { }

	public InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	[CompilerGenerated]
	public float get_SpeedupModifier() { }

}

