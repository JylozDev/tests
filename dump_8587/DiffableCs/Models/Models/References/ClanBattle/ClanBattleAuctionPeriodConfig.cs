namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleAuctionPeriodConfig
{
	[CompilerGenerated]
	private readonly long <Period>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <PeriodStartTs>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <BetsPhaseDuration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <ClanBattleStartTsSincePeriodStart>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <ClanBattleStartOffsetTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <ClanBattleStartOffsetsCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <ClanBattleDefaultStartOffsetIndex>k__BackingField; //Field offset: 0x3C

	public long BetsPhaseDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ClanBattleDefaultStartOffsetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ClanBattleStartOffsetsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long ClanBattleStartOffsetTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ClanBattleStartTsSincePeriodStart
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long Period
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PeriodStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleAuctionPeriodConfig(long period, long periodStartTs, long betsPhaseDuration, long clanBattleStartTsSincePeriodStart, long clanBattleStartOffsetTime, int clanBattleStartOffsetsCount, int clanBattleDefaultStartOffsetIndex) { }

	[CompilerGenerated]
	public long get_BetsPhaseDuration() { }

	[CompilerGenerated]
	public int get_ClanBattleDefaultStartOffsetIndex() { }

	[CompilerGenerated]
	public int get_ClanBattleStartOffsetsCount() { }

	[CompilerGenerated]
	public long get_ClanBattleStartOffsetTime() { }

	[CompilerGenerated]
	public long get_ClanBattleStartTsSincePeriodStart() { }

	[CompilerGenerated]
	public long get_Period() { }

	[CompilerGenerated]
	public long get_PeriodStartTs() { }

}

