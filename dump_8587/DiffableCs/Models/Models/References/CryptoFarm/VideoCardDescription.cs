namespace Models.References.CryptoFarm;

[BinarySerializable]
public class VideoCardDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <ResourcePoints>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <Power>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x28

	public bool IsBroken
	{
		 get { } //Length: 2978
	}

	public InventoryItemDescription Item
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Power
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ResourcePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public VideoCardDescription(string id, int index, int resourcePoints, int power, Func<InventoryItemDescription> itemFunc) { }

	public bool get_IsBroken() { }

	public InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	[CompilerGenerated]
	public int get_Power() { }

	[CompilerGenerated]
	public int get_ResourcePoints() { }

}

