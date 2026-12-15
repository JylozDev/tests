namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> <AdditionalSlotDescriptionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CargoOpenWorkbenchSpeedupUpgradeDescription> <SpeedupDescriptionFunc>k__BackingField; //Field offset: 0x28

	public CargoOpenWorkbenchAdditionalSlotUpgradeDescription AdditionalSlotDescription
	{
		 get { } //Length: 37
	}

	public Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsAdditionalSlot
	{
		 get { } //Length: 49
	}

	public CargoOpenWorkbenchSpeedupUpgradeDescription SpeedupDescription
	{
		 get { } //Length: 37
	}

	public Func<CargoOpenWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchUpgradeDescription(string id, int index, Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> additionalSlotDescriptionFunc, Func<CargoOpenWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc) { }

	public CargoOpenWorkbenchAdditionalSlotUpgradeDescription get_AdditionalSlotDescription() { }

	[CompilerGenerated]
	public Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> get_AdditionalSlotDescriptionFunc() { }

	public bool get_IsAdditionalSlot() { }

	public CargoOpenWorkbenchSpeedupUpgradeDescription get_SpeedupDescription() { }

	[CompilerGenerated]
	public Func<CargoOpenWorkbenchSpeedupUpgradeDescription> get_SpeedupDescriptionFunc() { }

}

