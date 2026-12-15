namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchBonusConfig
{
	[CompilerGenerated]
	private readonly MoneyWorkbenchBonusEntry[] <BonusPerAmount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <BrokenCablePenaltyPercent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <RepairBrokenCableDuration>k__BackingField; //Field offset: 0x20

	public MoneyWorkbenchBonusEntry[] BonusPerAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int BrokenCablePenaltyPercent
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long RepairBrokenCableDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MoneyWorkbenchBonusConfig(MoneyWorkbenchBonusEntry[] bonusPerAmount, int brokenCablePenaltyPercent, long repairBrokenCableDuration) { }

	[CompilerGenerated]
	public MoneyWorkbenchBonusEntry[] get_BonusPerAmount() { }

	[CompilerGenerated]
	public int get_BrokenCablePenaltyPercent() { }

	[CompilerGenerated]
	public long get_RepairBrokenCableDuration() { }

}

