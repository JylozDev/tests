namespace Models.References.Container;

[BinarySerializable]
public class ContainerDrillDescription : EnumItem
{
	[CompilerGenerated]
	private readonly bool <CanBeDrilled>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <DrillTime>k__BackingField; //Field offset: 0x28

	public bool CanBeDrilled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long DrillTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContainerDrillDescription(string id, int index, bool canBeDrilled, long drillTime) { }

	[CompilerGenerated]
	public bool get_CanBeDrilled() { }

	[CompilerGenerated]
	public long get_DrillTime() { }

}

