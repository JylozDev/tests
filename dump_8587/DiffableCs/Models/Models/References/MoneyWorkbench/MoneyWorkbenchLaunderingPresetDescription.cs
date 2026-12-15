namespace Models.References.MoneyWorkbench;

public class MoneyWorkbenchLaunderingPresetDescription
{
	[CompilerGenerated]
	private static readonly MoneyWorkbenchLaunderingPresetDescription <Develop>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly long <Period>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <DirtyCashPerPeriodBase>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <DirtyToCleanCashModifier>k__BackingField; //Field offset: 0x1C

	public static MoneyWorkbenchLaunderingPresetDescription Develop
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public int DirtyCashPerPeriodBase
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float DirtyToCleanCashModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long Period
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static MoneyWorkbenchLaunderingPresetDescription() { }

	private MoneyWorkbenchLaunderingPresetDescription(long period, int dirtyCashPerPeriodBase, float dirtyToCleanCashModifier) { }

	[CompilerGenerated]
	public static MoneyWorkbenchLaunderingPresetDescription get_Develop() { }

	[CompilerGenerated]
	public int get_DirtyCashPerPeriodBase() { }

	[CompilerGenerated]
	public float get_DirtyToCleanCashModifier() { }

	[CompilerGenerated]
	public long get_Period() { }

}

