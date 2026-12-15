namespace Models.ReferencesProject.Descriptions.BattlePass;

public static class BattlePassDescriptions
{
	private static readonly Enum<BattlePassDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly BattlePassDescription <BattlePass1>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly BattlePassDescription <BattlePass2>k__BackingField; //Field offset: 0x10

	public static BattlePassDescription BattlePass1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static BattlePassDescription BattlePass2
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<BattlePassDescription> Enum
	{
		 get { } //Length: 78
	}

	private static BattlePassDescriptions() { }

	[CompilerGenerated]
	public static BattlePassDescription get_BattlePass1() { }

	[CompilerGenerated]
	public static BattlePassDescription get_BattlePass2() { }

	public static ReadOnlyEnum<BattlePassDescription> get_Enum() { }

	private static BattlePassDescription New(string id, long startTs, long endTs, int premiumCryptoCoinsPrice, IReadOnlyList<BattlePassPageDescription> pages, IReadOnlyList<BattlePassPremiumRewardDescription> startingRewards, BattlePassPremiumRewardDescription mainReward, BattlePassRepeatableRewardDescription repeatableReward) { }

}

