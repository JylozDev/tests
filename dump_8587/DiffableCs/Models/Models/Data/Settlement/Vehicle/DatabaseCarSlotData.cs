namespace Models.Data.Settlement.Vehicle;

public class DatabaseCarSlotData : DatabaseVehicleSlotData<CarDescription>
{
	[CompilerGenerated]
	private readonly CarUpgradesSlotsData <UpgradesSlots>k__BackingField; //Field offset: 0x40

	public CarUpgradesSlotsData UpgradesSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DatabaseCarSlotData() { }

	[CompilerGenerated]
	public CarUpgradesSlotsData get_UpgradesSlots() { }

}

