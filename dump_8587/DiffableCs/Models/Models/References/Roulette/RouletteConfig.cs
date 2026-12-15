namespace Models.References.Roulette;

[BinarySerializable]
public class RouletteConfig
{
	public const int NoWinningNumber = -1; //Field offset: 0x0
	public const int MaxWinningNumber = 36; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <MaxBetAmount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxRewardAmount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <ClientNotificationThreshold>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<RouletteChipDescription>> <LazyChipOrderToConvert>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<RoulettePhaseDescription> <BetPhaseFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<RoulettePhaseDescription> <RollPhaseFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<RoulettePhaseDescription> <DollyPhaseFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<RoulettePhaseDescription> <RewardPhaseFunc>k__BackingField; //Field offset: 0x40

	public RoulettePhaseDescription BetPhase
	{
		 get { } //Length: 37
	}

	public Func<RoulettePhaseDescription> BetPhaseFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<RouletteChipDescription> ChipOrderToConvert
	{
		 get { } //Length: 68
	}

	public int ClientNotificationThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RoulettePhaseDescription DollyPhase
	{
		 get { } //Length: 37
	}

	public Func<RoulettePhaseDescription> DollyPhaseFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<RouletteChipDescription>> LazyChipOrderToConvert
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxBetAmount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MaxRewardAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RoulettePhaseDescription RewardPhase
	{
		 get { } //Length: 37
	}

	public Func<RoulettePhaseDescription> RewardPhaseFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RoulettePhaseDescription RollPhase
	{
		 get { } //Length: 37
	}

	public Func<RoulettePhaseDescription> RollPhaseFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RouletteConfig(int maxBetAmount, int maxRewardAmount, int clientNotificationThreshold, Lazy<IReadOnlyList`1<RouletteChipDescription>> lazyChipOrderToConvert, Func<RoulettePhaseDescription> betPhaseFunc, Func<RoulettePhaseDescription> rollPhaseFunc, Func<RoulettePhaseDescription> dollyPhaseFunc, Func<RoulettePhaseDescription> rewardPhaseFunc) { }

	public RoulettePhaseDescription get_BetPhase() { }

	[CompilerGenerated]
	public Func<RoulettePhaseDescription> get_BetPhaseFunc() { }

	public IReadOnlyList<RouletteChipDescription> get_ChipOrderToConvert() { }

	[CompilerGenerated]
	public int get_ClientNotificationThreshold() { }

	public RoulettePhaseDescription get_DollyPhase() { }

	[CompilerGenerated]
	public Func<RoulettePhaseDescription> get_DollyPhaseFunc() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<RouletteChipDescription>> get_LazyChipOrderToConvert() { }

	[CompilerGenerated]
	public int get_MaxBetAmount() { }

	[CompilerGenerated]
	public int get_MaxRewardAmount() { }

	public RoulettePhaseDescription get_RewardPhase() { }

	[CompilerGenerated]
	public Func<RoulettePhaseDescription> get_RewardPhaseFunc() { }

	public RoulettePhaseDescription get_RollPhase() { }

	[CompilerGenerated]
	public Func<RoulettePhaseDescription> get_RollPhaseFunc() { }

}

