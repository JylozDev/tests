namespace Models.References.DefenseBlock;

[BinarySerializable]
public class DefenseBlockDefenseModuleDescription : EnumItem
{
	[CompilerGenerated]
	private readonly int <DefensePoints>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x28

	public int DefensePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockDefenseModuleDescription(string id, int index, int defensePoints, Func<InventoryItemDescription> itemFunc) { }

	[CompilerGenerated]
	public int get_DefensePoints() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	public InventoryItemDescription GetItem() { }

}

