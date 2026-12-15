namespace Models.References.Debt;

[BinarySerializable]
public class DebtConfig
{
	[CompilerGenerated]
	private readonly int <CoinsAmount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<DebtRewardItemDescription> <Rewards>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <ImprisonmentYearsBonus>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<TutorialStepDescription> <UnlockTutorialStepFunc>k__BackingField; //Field offset: 0x28

	public int CoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int ImprisonmentYearsBonus
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<DebtRewardItemDescription> Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TutorialStepDescription UnlockTutorialStep
	{
		 get { } //Length: 37
	}

	public Func<TutorialStepDescription> UnlockTutorialStepFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DebtConfig(int coinsAmount, IReadOnlyList<DebtRewardItemDescription> rewards, int imprisonmentYearsBonus, Func<TutorialStepDescription> unlockTutorialStepFunc) { }

	[CompilerGenerated]
	public int get_CoinsAmount() { }

	[CompilerGenerated]
	public int get_ImprisonmentYearsBonus() { }

	[CompilerGenerated]
	public IReadOnlyList<DebtRewardItemDescription> get_Rewards() { }

	public TutorialStepDescription get_UnlockTutorialStep() { }

	[CompilerGenerated]
	public Func<TutorialStepDescription> get_UnlockTutorialStepFunc() { }

}

