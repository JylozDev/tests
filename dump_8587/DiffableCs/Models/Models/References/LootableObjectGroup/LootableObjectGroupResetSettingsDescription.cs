namespace Models.References.LootableObjectGroup;

[BinarySerializable]
public class LootableObjectGroupResetSettingsDescription
{
	[CompilerGenerated]
	private readonly long <ResetTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ProlongResetTime>k__BackingField; //Field offset: 0x18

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

	public LootableObjectGroupResetSettingsDescription(long resetTime, long prolongResetTime) { }

	[CompilerGenerated]
	public long get_ProlongResetTime() { }

	[CompilerGenerated]
	public long get_ResetTime() { }

}

