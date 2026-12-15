namespace Models.References;

public class StopRoomByPlayersCountPreset
{
	public static readonly StopRoomByPlayersCountPreset Default; //Field offset: 0x0
	public static readonly StopRoomByPlayersCountPreset Disabled; //Field offset: 0x8
	[CompilerGenerated]
	private readonly long <CheckPeriod>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <PlayersDisconnectTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MinPlayersCount>k__BackingField; //Field offset: 0x20

	public long CheckPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MinPlayersCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long PlayersDisconnectTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static StopRoomByPlayersCountPreset() { }

	private StopRoomByPlayersCountPreset(long checkPeriod, long playersDisconnectTime, int minPlayersCount) { }

	[CompilerGenerated]
	public long get_CheckPeriod() { }

	[CompilerGenerated]
	public int get_MinPlayersCount() { }

	[CompilerGenerated]
	public long get_PlayersDisconnectTime() { }

}

