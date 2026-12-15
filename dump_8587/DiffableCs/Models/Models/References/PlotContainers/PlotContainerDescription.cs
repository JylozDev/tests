namespace Models.References.PlotContainers;

[BinarySerializable]
public class PlotContainerDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <BreachTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<InventoryCellsSizeDescription> <InventoryCellsSizeDescriptionFunc>k__BackingField; //Field offset: 0x28

	public long BreachTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryCellsSizeDescription InventoryCellsSizeDescription
	{
		 get { } //Length: 37
	}

	public Func<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotContainerDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryCellsSizeDescriptionFunc, long breachTime) { }

	[CompilerGenerated]
	public long get_BreachTime() { }

	public InventoryCellsSizeDescription get_InventoryCellsSizeDescription() { }

	[CompilerGenerated]
	public Func<InventoryCellsSizeDescription> get_InventoryCellsSizeDescriptionFunc() { }

}

