namespace Models.Models.LaunderingRules;

public struct MoneyWorkbenchLaunderingBonuses
{
	[CompilerGenerated]
	private readonly float <DirtyCashPerPeriodModifier>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly long <VipEndTs>k__BackingField; //Field offset: 0x8

	public float DirtyCashPerPeriodModifier
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 523
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long VipEndTs
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public MoneyWorkbenchLaunderingBonuses(float dirtyCashPerPeriodModifier, long vipEndTs) { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_DirtyCashPerPeriodModifier() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_VipEndTs() { }

	[CompilerGenerated]
	public void set_DirtyCashPerPeriodModifier(float value) { }

	[CompilerGenerated]
	public void set_VipEndTs(long value) { }

}

