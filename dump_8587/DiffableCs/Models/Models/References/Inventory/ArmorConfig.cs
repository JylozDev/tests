namespace Models.References.Inventory;

[BinarySerializable]
public class ArmorConfig
{
	[CompilerGenerated]
	private readonly int <SegmentAmount>k__BackingField; //Field offset: 0x10

	public int SegmentAmount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public ArmorConfig(int segmentAmount) { }

	public int CalculateRestoredAmount(int segmentsToAdd, int currentAmount, int maxSegmentsCount) { }

	[CompilerGenerated]
	public int get_SegmentAmount() { }

}

