namespace Models.Models.CargoInventory;

public class CarCargoInventoryModel : CargoInventoryModel
{
	private readonly int _startSlotsCount; //Field offset: 0x18
	private readonly IPrimitiveModel<Int32> _additionalSlotsCount; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxSlotsCount>k__BackingField; //Field offset: 0x28

	public virtual int MaxSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public virtual int SlotsCount
	{
		 get { } //Length: 85
	}

	public CarCargoInventoryModel(CargoInventoryData data, VehicleTrunkInventorySettingsDescription trunkSettings, IPrimitiveModel<Int32> additionalSlotsCount) { }

	[CompilerGenerated]
	public virtual int get_MaxSlotsCount() { }

	public virtual int get_SlotsCount() { }

}

