namespace Models.Data;

public class PlotCarData : PlotVehicleData<CarDescription>
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsHoodOpened>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly CarUpgradesSlotsData <UpgradesSlots>k__BackingField; //Field offset: 0x60

	public IPrimitiveData<Boolean> IsHoodOpened
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarUpgradesSlotsData UpgradesSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotCarData(DatabaseCarSlotData data) { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsHoodOpened() { }

	[CompilerGenerated]
	public CarUpgradesSlotsData get_UpgradesSlots() { }

}

