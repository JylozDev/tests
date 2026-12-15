namespace Models.References.Surrender;

[BinarySerializable]
public class SurrenderCommandConfig
{
	[CompilerGenerated]
	private readonly long <CooldownTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <ScreamTime>k__BackingField; //Field offset: 0x18

	public long CooldownTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ScreamTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SurrenderCommandConfig(long cooldownTime, long screamTime) { }

	[CompilerGenerated]
	public long get_CooldownTime() { }

	[CompilerGenerated]
	public long get_ScreamTime() { }

}

