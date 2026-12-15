namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<MoneyWorkbenchSpeedupUpgradeDescription> <SpeedupDescriptionFunc>k__BackingField; //Field offset: 0x20

	public MoneyWorkbenchSpeedupUpgradeDescription SpeedupDescription
	{
		 get { } //Length: 37
	}

	public Func<MoneyWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MoneyWorkbenchUpgradeDescription(string id, int index, Func<MoneyWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc) { }

	public MoneyWorkbenchSpeedupUpgradeDescription get_SpeedupDescription() { }

	[CompilerGenerated]
	public Func<MoneyWorkbenchSpeedupUpgradeDescription> get_SpeedupDescriptionFunc() { }

}

