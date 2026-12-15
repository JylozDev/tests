namespace Models.References.PersonalDisconnectTimer;

[BinarySerializable]
public class PersonalDisconnectTimerConfig
{
	[CompilerGenerated]
	private readonly long <PlayerLifeTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <PlayerShownLifeTime>k__BackingField; //Field offset: 0x18

	public long PlayerLifeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PlayerShownLifeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PersonalDisconnectTimerConfig(long playerLifeTime, long playerShownLifeTime) { }

	[CompilerGenerated]
	public long get_PlayerLifeTime() { }

	[CompilerGenerated]
	public long get_PlayerShownLifeTime() { }

}

