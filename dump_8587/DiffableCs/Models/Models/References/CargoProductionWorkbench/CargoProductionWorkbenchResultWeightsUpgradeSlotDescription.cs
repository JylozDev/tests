namespace Models.References.CargoProductionWorkbench;

[BinarySerializable]
public class CargoProductionWorkbenchResultWeightsUpgradeSlotDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x20

	public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchResultWeightsUpgradeSlotDescription(string id, int index, Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> typeFunc) { }

	public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> get_TypeFunc() { }

}

