namespace Models.Models.PlayerVehicles;

public class PlayerVehiclesModel
{
	[CompilerGenerated]
	private readonly IOwnedItemsModel<CarDescription> <OwnedCars>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IOwnedItemsModel<HelicopterDescription> <OwnedHelicopters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SelectedVehiclesModel<CarSlotDescription, CarDescription> <SelectedCars>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SelectedVehiclesModel<HelicopterSlotDescription, HelicopterDescription> <SelectedHelicopters>k__BackingField; //Field offset: 0x28

	public IOwnedItemsModel<CarDescription> OwnedCars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IOwnedItemsModel<HelicopterDescription> OwnedHelicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SelectedVehiclesModel<CarSlotDescription, CarDescription> SelectedCars
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SelectedVehiclesModel<HelicopterSlotDescription, HelicopterDescription> SelectedHelicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerVehiclesModel(PlayerVehiclesData data) { }

	public void Clear() { }

	[CompilerGenerated]
	public IOwnedItemsModel<CarDescription> get_OwnedCars() { }

	[CompilerGenerated]
	public IOwnedItemsModel<HelicopterDescription> get_OwnedHelicopters() { }

	[CompilerGenerated]
	public SelectedVehiclesModel<CarSlotDescription, CarDescription> get_SelectedCars() { }

	[CompilerGenerated]
	public SelectedVehiclesModel<HelicopterSlotDescription, HelicopterDescription> get_SelectedHelicopters() { }

}

