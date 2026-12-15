namespace Models.References;

[BinarySerializable]
public class CharacterImmuneStateConfig
{
	[CompilerGenerated]
	private readonly long <Duration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <DurationAfterInterrupt>k__BackingField; //Field offset: 0x18

	public long Duration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long DurationAfterInterrupt
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterImmuneStateConfig(long duration, long durationAfterInterrupt) { }

	[CompilerGenerated]
	public long get_Duration() { }

	[CompilerGenerated]
	public long get_DurationAfterInterrupt() { }

}

