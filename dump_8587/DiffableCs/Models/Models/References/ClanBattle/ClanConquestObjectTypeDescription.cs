namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanConquestObjectTypeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly float <LaunderingDirtyCashPerPeriodModifier>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <ClanBattleBetMinAmount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <CashReward>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<ClanBattleTierDescription> <ClanBattleTierFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly RealmVersionedBoolValues <IsEnabled>k__BackingField; //Field offset: 0x38

	public int CashReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ClanBattleBetMinAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ClanBattleTierDescription ClanBattleTier
	{
		 get { } //Length: 37
	}

	public Func<ClanBattleTierDescription> ClanBattleTierFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmVersionedBoolValues IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float LaunderingDirtyCashPerPeriodModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public ClanConquestObjectTypeDescription(string id, int index, float launderingDirtyCashPerPeriodModifier, int clanBattleBetMinAmount, int cashReward, Func<ClanBattleTierDescription> clanBattleTierFunc, RealmVersionedBoolValues isEnabled) { }

	[CompilerGenerated]
	public int get_CashReward() { }

	[CompilerGenerated]
	public int get_ClanBattleBetMinAmount() { }

	public ClanBattleTierDescription get_ClanBattleTier() { }

	[CompilerGenerated]
	public Func<ClanBattleTierDescription> get_ClanBattleTierFunc() { }

	[CompilerGenerated]
	public RealmVersionedBoolValues get_IsEnabled() { }

	[CompilerGenerated]
	public float get_LaunderingDirtyCashPerPeriodModifier() { }

}

