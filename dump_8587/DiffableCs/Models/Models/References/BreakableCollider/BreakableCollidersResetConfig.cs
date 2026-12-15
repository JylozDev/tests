namespace Models.References.BreakableCollider;

[BinarySerializable]
public class BreakableCollidersResetConfig : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <ResetTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <ProlongResetTime>k__BackingField; //Field offset: 0x28

	public long ProlongResetTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ResetTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableCollidersResetConfig(string id, int index, long resetTime, long prolongResetTime) { }

	[CompilerGenerated]
	public long get_ProlongResetTime() { }

	[CompilerGenerated]
	public long get_ResetTime() { }

}

