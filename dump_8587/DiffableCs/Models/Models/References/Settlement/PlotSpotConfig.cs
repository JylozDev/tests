namespace Models.References.Settlement;

[BinarySerializable]
public class PlotSpotConfig
{
	[CompilerGenerated]
	private readonly int <MaxPresetsCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <EmptyPresetIndex>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <MaxSpotsCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <EmptySpotIndex>k__BackingField; //Field offset: 0x1C

	public int EmptyPresetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int EmptySpotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxPresetsCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxSpotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PlotSpotConfig(int maxPresetsCount, int emptyPresetIndex, int maxSpotsCount, int emptySpotIndex) { }

	[CompilerGenerated]
	public int get_EmptyPresetIndex() { }

	[CompilerGenerated]
	public int get_EmptySpotIndex() { }

	[CompilerGenerated]
	public int get_MaxPresetsCount() { }

	[CompilerGenerated]
	public int get_MaxSpotsCount() { }

}

