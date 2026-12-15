namespace Models.References.Container;

[BinarySerializable]
public class DrillConfig
{
	[CompilerGenerated]
	private readonly long <SetDrillTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <RemoveDrillTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <RemoveDrillCoinsReward>k__BackingField; //Field offset: 0x20

	public int RemoveDrillCoinsReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long RemoveDrillTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SetDrillTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DrillConfig(long setDrillTime, long removeDrillTime, int removeDrillCoinsReward) { }

	[CompilerGenerated]
	public int get_RemoveDrillCoinsReward() { }

	[CompilerGenerated]
	public long get_RemoveDrillTime() { }

	[CompilerGenerated]
	public long get_SetDrillTime() { }

}

