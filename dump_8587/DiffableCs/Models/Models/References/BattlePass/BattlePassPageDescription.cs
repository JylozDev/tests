namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassPageDescription
{
	[CompilerGenerated]
	private readonly int <UnlockThreshold>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<BattlePassFreeRewardDescription> <FreeRewards>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyList<BattlePassPremiumRewardDescription> <PremiumRewards>k__BackingField; //Field offset: 0x20

	public IReadOnlyList<BattlePassFreeRewardDescription> FreeRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<BattlePassPremiumRewardDescription> PremiumRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int UnlockThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public BattlePassPageDescription(int unlockThreshold, IReadOnlyList<BattlePassFreeRewardDescription> freeRewards, IReadOnlyList<BattlePassPremiumRewardDescription> premiumRewards) { }

	[CompilerGenerated]
	public IReadOnlyList<BattlePassFreeRewardDescription> get_FreeRewards() { }

	[CompilerGenerated]
	public IReadOnlyList<BattlePassPremiumRewardDescription> get_PremiumRewards() { }

	[CompilerGenerated]
	public int get_UnlockThreshold() { }

	public static BattlePassPageDescription New(int unlockThreshold, IReadOnlyList<BattlePassFreeRewardDescription> freeRewards, IReadOnlyList<BattlePassPremiumRewardDescription> premiumRewards) { }

}

