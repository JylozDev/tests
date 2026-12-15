namespace Models.References.Surrender;

[BinarySerializable]
public class SurrenderConfig
{
	[CompilerGenerated]
	private readonly long <EnterTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <CooldownTime>k__BackingField; //Field offset: 0x18

	public long CooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long EnterTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SurrenderConfig(long enterTime, long cooldownTime) { }

	[CompilerGenerated]
	public long get_CooldownTime() { }

	[CompilerGenerated]
	public long get_EnterTime() { }

}

