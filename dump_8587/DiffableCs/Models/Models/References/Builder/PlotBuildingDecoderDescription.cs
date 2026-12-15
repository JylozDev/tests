namespace Models.References.Builder;

[BinarySerializable]
public class PlotBuildingDecoderDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <CastDuration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <DefensePoints>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x30

	public long CastDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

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

	public PlotBuildingDecoderDescription(string id, int index, int defensePoints, long castDuration, Func<InventoryItemDescription> itemFunc) { }

	[CompilerGenerated]
	public long get_CastDuration() { }

	[CompilerGenerated]
	public int get_DefensePoints() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	public InventoryItemDescription GetItem() { }

}

