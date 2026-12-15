namespace Models.References.CargoExchangeWorkbench;

[BinarySerializable]
public class CargoExchangeWorkbenchUpgradeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> <SpeedupDescriptionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> <AdditionalSlotFunc>k__BackingField; //Field offset: 0x28

	public CargoExchangeWorkbenchAdditionalSlotUpgradeDescription AdditionalSlot
	{
		 get { } //Length: 37
	}

	public Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchSpeedupUpgradeDescription SpeedupDescription
	{
		 get { } //Length: 37
	}

	public Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoExchangeWorkbenchUpgradeDescription(string id, int index, Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc, Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> additionalSlotFunc) { }

	public CargoExchangeWorkbenchAdditionalSlotUpgradeDescription get_AdditionalSlot() { }

	[CompilerGenerated]
	public Func<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> get_AdditionalSlotFunc() { }

	public CargoExchangeWorkbenchSpeedupUpgradeDescription get_SpeedupDescription() { }

	[CompilerGenerated]
	public Func<CargoExchangeWorkbenchSpeedupUpgradeDescription> get_SpeedupDescriptionFunc() { }

}

