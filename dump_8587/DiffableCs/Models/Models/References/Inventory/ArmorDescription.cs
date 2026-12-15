namespace Models.References.Inventory;

[BinarySerializable]
public class ArmorDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <SegmentsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <BlockingRate>k__BackingField; //Field offset: 0x24

	public float BlockingRate
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int SegmentsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ArmorDescription(string id, int index, int segmentsCount, float blockingRate) { }

	[CompilerGenerated]
	public float get_BlockingRate() { }

	[CompilerGenerated]
	public int get_SegmentsCount() { }

}

