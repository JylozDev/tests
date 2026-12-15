namespace Models.References.CargoChargeWorkbench;

[BinarySerializable]
public class CargoChargeWorkbenchSpeedupUpgradeSlotDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x20

	public CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoChargeWorkbenchSpeedupUpgradeSlotDescription(string id, int index, Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> typeFunc) { }

	public CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> get_TypeFunc() { }

}

