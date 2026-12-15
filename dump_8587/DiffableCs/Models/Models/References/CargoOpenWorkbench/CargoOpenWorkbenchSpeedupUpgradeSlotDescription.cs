namespace Models.References.CargoOpenWorkbench;

[BinarySerializable]
public class CargoOpenWorkbenchSpeedupUpgradeSlotDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x20

	public CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoOpenWorkbenchSpeedupUpgradeSlotDescription(string id, int index, Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> typeFunc) { }

	public CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<CargoOpenWorkbenchSpeedupUpgradeSlotTypeDescription> get_TypeFunc() { }

}

