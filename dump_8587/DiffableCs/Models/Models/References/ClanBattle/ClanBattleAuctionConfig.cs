namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleAuctionConfig
{
	[CompilerGenerated]
	private readonly Func<TierDescription> <SectorTierAvailableForBetIfNoSectorOwnedFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <ClanBattleBetExpiringResource>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <ChangeStartOffsetIndexExpiringResource>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ClanBattleAuctionPeriodConfig <SectorsAuctionPeriodConfig>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ClanBattleAuctionPeriodConfig <ObjectsAuctionPeriodConfig>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <ClanBattlePeriodIndexMax>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <ClanBattleStartOffsetsCountMax>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly long <BetPhaseEndMaxAdditionalTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <AppointmentEndMinAdditionalTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly long <AppointmentEndMaxAdditionalTime>k__BackingField; //Field offset: 0x50

	public long AppointmentEndMaxAdditionalTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long AppointmentEndMinAdditionalTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long BetPhaseEndMaxAdditionalTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription ChangeStartOffsetIndexExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExpiringResourceDescription ClanBattleBetExpiringResource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ClanBattlePeriodIndexMax
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ClanBattleStartOffsetsCountMax
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ClanBattleAuctionPeriodConfig ObjectsAuctionPeriodConfig
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleAuctionPeriodConfig SectorsAuctionPeriodConfig
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TierDescription SectorTierAvailableForBetIfNoSectorOwned
	{
		 get { } //Length: 37
	}

	public Func<TierDescription> SectorTierAvailableForBetIfNoSectorOwnedFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleAuctionConfig(int clanBattlePeriodIndexMax, int clanBattleStartOffsetsCountMax, long betPhaseEndMaxAdditionalTime, long appointmentEndMinAdditionalTime, long appointmentEndMaxAdditionalTime, Func<TierDescription> sectorTierAvailableForBetIfNoSectorOwnedFunc, ExpiringResourceDescription clanBattleBetExpiringResource, ExpiringResourceDescription changeStartOffsetIndexExpiringResource, ClanBattleAuctionPeriodConfig sectorsAuctionPeriodConfig, ClanBattleAuctionPeriodConfig objectsAuctionPeriodConfig) { }

	[CompilerGenerated]
	public long get_AppointmentEndMaxAdditionalTime() { }

	[CompilerGenerated]
	public long get_AppointmentEndMinAdditionalTime() { }

	[CompilerGenerated]
	public long get_BetPhaseEndMaxAdditionalTime() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_ChangeStartOffsetIndexExpiringResource() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_ClanBattleBetExpiringResource() { }

	[CompilerGenerated]
	public int get_ClanBattlePeriodIndexMax() { }

	[CompilerGenerated]
	public int get_ClanBattleStartOffsetsCountMax() { }

	[CompilerGenerated]
	public ClanBattleAuctionPeriodConfig get_ObjectsAuctionPeriodConfig() { }

	[CompilerGenerated]
	public ClanBattleAuctionPeriodConfig get_SectorsAuctionPeriodConfig() { }

	public TierDescription get_SectorTierAvailableForBetIfNoSectorOwned() { }

	[CompilerGenerated]
	public Func<TierDescription> get_SectorTierAvailableForBetIfNoSectorOwnedFunc() { }

}

