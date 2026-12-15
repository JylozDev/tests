namespace Models.References.LootNode;

[BinarySerializable]
public class LootNodeConfig
{
	[CompilerGenerated]
	private readonly int <MaxSteps>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <TakeTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <UnlockTime>k__BackingField; //Field offset: 0x20

	public int MaxSteps
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public long TakeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long UnlockTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodeConfig(int maxSteps, long takeTime, long unlockTime) { }

	[CompilerGenerated]
	public int get_MaxSteps() { }

	[CompilerGenerated]
	public long get_TakeTime() { }

	[CompilerGenerated]
	public long get_UnlockTime() { }

}

