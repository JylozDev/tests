namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleConfig
{
	[CompilerGenerated]
	private readonly Func<ClanBattleTierDescription> <SectorsClanBattleTierFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <CaptureFlagMaxProgress>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <CaptureFlagTickProgressHeatAmount>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <CaptureFlagTickProgressChillAmount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <ClanBattleJoinCooldown>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<LocationDescription> <SectorClanBattleLocationFunc>k__BackingField; //Field offset: 0x30

	public int CaptureFlagMaxProgress
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CaptureFlagTickProgressChillAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CaptureFlagTickProgressHeatAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long ClanBattleJoinCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationDescription SectorClanBattleLocation
	{
		 get { } //Length: 37
	}

	public Func<LocationDescription> SectorClanBattleLocationFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleTierDescription SectorsClanBattleTier
	{
		 get { } //Length: 37
	}

	public Func<ClanBattleTierDescription> SectorsClanBattleTierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleConfig(Func<ClanBattleTierDescription> sectorsClanBattleTierFunc, int captureFlagMaxProgress, int captureFlagTickProgressHeatAmount, int captureFlagTickProgressChillAmount, long clanBattleJoinCooldown, Func<LocationDescription> sectorClanBattleLocationFunc) { }

	[CompilerGenerated]
	public int get_CaptureFlagMaxProgress() { }

	[CompilerGenerated]
	public int get_CaptureFlagTickProgressChillAmount() { }

	[CompilerGenerated]
	public int get_CaptureFlagTickProgressHeatAmount() { }

	[CompilerGenerated]
	public long get_ClanBattleJoinCooldown() { }

	public LocationDescription get_SectorClanBattleLocation() { }

	[CompilerGenerated]
	public Func<LocationDescription> get_SectorClanBattleLocationFunc() { }

	public ClanBattleTierDescription get_SectorsClanBattleTier() { }

	[CompilerGenerated]
	public Func<ClanBattleTierDescription> get_SectorsClanBattleTierFunc() { }

}

