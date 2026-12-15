namespace Models.References.Safe;

[BinarySerializable]
public class CloseSafeDoorConfig
{
	[CompilerGenerated]
	private readonly long <CloseSafeTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <CloseSafeCoinsReward>k__BackingField; //Field offset: 0x18

	public int CloseSafeCoinsReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long CloseSafeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CloseSafeDoorConfig(long closeSafeTime, int closeSafeCoinsReward) { }

	[CompilerGenerated]
	public int get_CloseSafeCoinsReward() { }

	[CompilerGenerated]
	public long get_CloseSafeTime() { }

}

