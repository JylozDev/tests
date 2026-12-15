namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <MaxDirtyCashAmount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <SpeedupUpgradesCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly LaunderingAnalyticsDescription <AnalyticsSource>k__BackingField; //Field offset: 0x28

	public LaunderingAnalyticsDescription AnalyticsSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxDirtyCashAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SpeedupUpgradesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public MoneyWorkbenchDescription(string id, int index, int maxDirtyCashAmount, int speedupUpgradesCount, LaunderingAnalyticsDescription analyticsSource) { }

	[CompilerGenerated]
	public LaunderingAnalyticsDescription get_AnalyticsSource() { }

	[CompilerGenerated]
	public int get_MaxDirtyCashAmount() { }

	[CompilerGenerated]
	public int get_SpeedupUpgradesCount() { }

}

