namespace Models.ReferencesProject.Descriptions.Debt;

public static class DebtConfigs
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TutorialStepDescription <.cctor>b__5_0() { }

	}

	[CompilerGenerated]
	private static readonly DebtConfig <Default>k__BackingField; //Field offset: 0x0

	public static DebtConfig Default
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static DebtConfigs() { }

	[CompilerGenerated]
	public static DebtConfig get_Default() { }

	private static DebtRewardItemDescription Item(TItem item) { }

	private static DebtConfig New(int coinsAmount, IReadOnlyList<DebtRewardItemDescription> rewards, int imprisonmentYearsBonus, Func<TutorialStepDescription> unlockTutorialStepFunc) { }

}

