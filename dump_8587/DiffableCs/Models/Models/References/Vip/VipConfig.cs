namespace Models.References.Vip;

[BinarySerializable]
public class VipConfig
{
	[CompilerGenerated]
	private readonly int <LaunderingSpeedBonusPercent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <CopRewardBonusPercent>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <PrisonConversionValueBonusPercent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MoneyStashExtraLinesCount>k__BackingField; //Field offset: 0x1C

	public int CopRewardBonusPercent
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int LaunderingSpeedBonusPercent
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MoneyStashExtraLinesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int PrisonConversionValueBonusPercent
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public VipConfig(int launderingSpeedBonusPercent, int copRewardBonusPercent, int prisonConversionValueBonusPercent, int moneyStashExtraLinesCount) { }

	[CompilerGenerated]
	public int get_CopRewardBonusPercent() { }

	[CompilerGenerated]
	public int get_LaunderingSpeedBonusPercent() { }

	[CompilerGenerated]
	public int get_MoneyStashExtraLinesCount() { }

	[CompilerGenerated]
	public int get_PrisonConversionValueBonusPercent() { }

}

