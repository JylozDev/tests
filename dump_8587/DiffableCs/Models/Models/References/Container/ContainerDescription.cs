namespace Models.References.Container;

[BinarySerializable]
public class ContainerDescription : EnumItem
{
	[CompilerGenerated]
	private readonly Func<ContainerTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<ContainerDrillDescription> <DrillFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <UnlockTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<CumulativeItemTypeDescription, Int32>> <PointsByCumulativeItem>k__BackingField; //Field offset: 0x38

	public ContainerDrillDescription Drill
	{
		 get { } //Length: 37
	}

	public Func<ContainerDrillDescription> DrillFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyDictionary`2<CumulativeItemTypeDescription, Int32>> PointsByCumulativeItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContainerTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<ContainerTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long UnlockTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContainerDescription(string id, int index, Func<ContainerTypeDescription> typeFunc, Func<ContainerDrillDescription> drillFunc, long unlockTime, Lazy<IReadOnlyDictionary`2<CumulativeItemTypeDescription, Int32>> pointsByCumulativeItem) { }

	public ContainerDrillDescription get_Drill() { }

	[CompilerGenerated]
	public Func<ContainerDrillDescription> get_DrillFunc() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<CumulativeItemTypeDescription, Int32>> get_PointsByCumulativeItem() { }

	public ContainerTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<ContainerTypeDescription> get_TypeFunc() { }

	[CompilerGenerated]
	public long get_UnlockTime() { }

}

