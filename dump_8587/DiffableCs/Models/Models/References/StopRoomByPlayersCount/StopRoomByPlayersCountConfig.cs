namespace Models.References.StopRoomByPlayersCount;

[BinarySerializable]
public class StopRoomByPlayersCountConfig
{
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

	public StopRoomByPlayersCountConfig(long checkPeriod, long playersDisconnectTime, int minPlayersCount) { }

	[CompilerGenerated]
	public long get_CheckPeriod() { }

	[CompilerGenerated]
	public int get_MinPlayersCount() { }

	[CompilerGenerated]
	public long get_PlayersDisconnectTime() { }

}

