namespace Models.Models.CargoProductionWorkbenchResultCargoSlot;

public class CargoProductionWorkbenchResultCargoSlotModel
{
	[CompilerGenerated]
	private readonly CargoProductionWorkbenchResultCargoSlotDescription <Slot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<CargoDescription> <Cargo>k__BackingField; //Field offset: 0x18

	public IPrimitiveModel<CargoDescription> Cargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchResultCargoSlotDescription Slot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoProductionWorkbenchResultCargoSlotModel(CargoProductionWorkbenchResultCargoSlotDescription slot, IPrimitiveData<CargoDescription> data) { }

	[CompilerGenerated]
	public IPrimitiveModel<CargoDescription> get_Cargo() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchResultCargoSlotDescription get_Slot() { }

}

