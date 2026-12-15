namespace Models.References;

public class PersonalDisconnectTimerPreset
{
	public static readonly PersonalDisconnectTimerPreset CityShooterDevelop; //Field offset: 0x0
	public static readonly PersonalDisconnectTimerPreset CityShooterNight; //Field offset: 0x8
	public static readonly PersonalDisconnectTimerPreset CityShooterPlaytest; //Field offset: 0x10
	public static readonly PersonalDisconnectTimerPreset CityShooterPerformance; //Field offset: 0x18
	public static readonly PersonalDisconnectTimerPreset Production; //Field offset: 0x20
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

	private static PersonalDisconnectTimerPreset() { }

	private PersonalDisconnectTimerPreset(long playerLifeTime, long playerShownLifeTime) { }

	[CompilerGenerated]
	public long get_PlayerLifeTime() { }

	[CompilerGenerated]
	public long get_PlayerShownLifeTime() { }

}

