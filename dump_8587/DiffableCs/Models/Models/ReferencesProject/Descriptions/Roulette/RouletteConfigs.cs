namespace Models.ReferencesProject.Descriptions.Roulette;

public static class RouletteConfigs
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public RoulettePhaseDescription betPhase; //Field offset: 0x10
		public RoulettePhaseDescription rollPhase; //Field offset: 0x18
		public RoulettePhaseDescription dollyPhase; //Field offset: 0x20
		public RoulettePhaseDescription rewardPhase; //Field offset: 0x28

		public <>c__DisplayClass0_0() { }

		internal RoulettePhaseDescription <New>b__0() { }

		internal RoulettePhaseDescription <New>b__1() { }

		internal RoulettePhaseDescription <New>b__2() { }

		internal RoulettePhaseDescription <New>b__3() { }

	}

	[CompilerGenerated]
	private static readonly RouletteConfig <Default>k__BackingField; //Field offset: 0x0

	public static RouletteConfig Default
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	private static RouletteConfigs() { }

	[CompilerGenerated]
	public static RouletteConfig get_Default() { }

	private static RouletteConfig New(int maxBetAmount, int maxRewardAmount, int clientNotificationThreshold, IReadOnlyList<RouletteChipDescription> chipOrderToConvert, RoulettePhaseDescription betPhase, RoulettePhaseDescription rollPhase, RoulettePhaseDescription dollyPhase, RoulettePhaseDescription rewardPhase) { }

}

