namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <StartTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <EndTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <PremiumCryptoCoinsPrice>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IReadOnlyList<BattlePassPageDescription> <Pages>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IReadOnlyList<BattlePassPremiumRewardDescription> <StartingRewards>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly BattlePassPremiumRewardDescription <MainReward>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly BattlePassRepeatableRewardDescription <RepeatableReward>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IReadOnlyList<BattlePassFreeRewardDescription> <FreeRewards>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <FreeRewardPageIndexes>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IReadOnlyList<BattlePassPremiumRewardDescription> <PremiumRewards>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IReadOnlyList<Int32> <PremiumRewardPageIndexes>k__BackingField; //Field offset: 0x70

	public long EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<Int32> FreeRewardPageIndexes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<BattlePassFreeRewardDescription> FreeRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePassPremiumRewardDescription MainReward
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<BattlePassPageDescription> Pages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int PremiumCryptoCoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<Int32> PremiumRewardPageIndexes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<BattlePassPremiumRewardDescription> PremiumRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePassRepeatableRewardDescription RepeatableReward
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<BattlePassPremiumRewardDescription> StartingRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePassDescription(string id, int index, long startTs, long endTs, int premiumCryptoCoinsPrice, IReadOnlyList<BattlePassPageDescription> pages, IReadOnlyList<BattlePassPremiumRewardDescription> startingRewards, BattlePassPremiumRewardDescription mainReward, BattlePassRepeatableRewardDescription repeatableReward) { }

	[CompilerGenerated]
	public long get_EndTs() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_FreeRewardPageIndexes() { }

	[CompilerGenerated]
	public IReadOnlyList<BattlePassFreeRewardDescription> get_FreeRewards() { }

	[CompilerGenerated]
	public BattlePassPremiumRewardDescription get_MainReward() { }

	[CompilerGenerated]
	public IReadOnlyList<BattlePassPageDescription> get_Pages() { }

	[CompilerGenerated]
	public int get_PremiumCryptoCoinsPrice() { }

	[CompilerGenerated]
	public IReadOnlyList<Int32> get_PremiumRewardPageIndexes() { }

	[CompilerGenerated]
	public IReadOnlyList<BattlePassPremiumRewardDescription> get_PremiumRewards() { }

	[CompilerGenerated]
	public BattlePassRepeatableRewardDescription get_RepeatableReward() { }

	[CompilerGenerated]
	public IReadOnlyList<BattlePassPremiumRewardDescription> get_StartingRewards() { }

	[CompilerGenerated]
	public long get_StartTs() { }

}

