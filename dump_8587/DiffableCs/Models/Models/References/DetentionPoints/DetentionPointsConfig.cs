namespace Models.References.DetentionPoints;

[BinarySerializable]
public class DetentionPointsConfig
{
	[CompilerGenerated]
	private readonly int <MaxAmount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <DecreaseTickDurationAfterIncreaseAmount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <DecreaseTickDuration>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <DecreaseTickAmount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <IncreasePointsForKnockdownCooldown>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <IncreasePointsForBlockEntitiesPeriod>k__BackingField; //Field offset: 0x38

	public int DecreaseTickAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long DecreaseTickDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long DecreaseTickDurationAfterIncreaseAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long IncreasePointsForBlockEntitiesPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long IncreasePointsForKnockdownCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxAmount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public DetentionPointsConfig(int maxAmount, long decreaseTickDurationAfterIncreaseAmount, long decreaseTickDuration, int decreaseTickAmount, long increasePointsForKnockdownCooldown, long increasePointsForBlockEntitiesPeriod) { }

	[CompilerGenerated]
	public int get_DecreaseTickAmount() { }

	[CompilerGenerated]
	public long get_DecreaseTickDuration() { }

	[CompilerGenerated]
	public long get_DecreaseTickDurationAfterIncreaseAmount() { }

	[CompilerGenerated]
	public long get_IncreasePointsForBlockEntitiesPeriod() { }

	[CompilerGenerated]
	public long get_IncreasePointsForKnockdownCooldown() { }

	[CompilerGenerated]
	public int get_MaxAmount() { }

}

