namespace Models.References.Vehicle.Seat;

[BinarySerializable]
public class VehicleSeatsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly VehicleSeatTypeDescription <SeatsType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Lazy<Dictionary`2<VehicleSeatSlotDescription, VehicleSeatDescription>> <SeatsLazy>k__BackingField; //Field offset: 0x28
	private Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> _seatsValue; //Field offset: 0x30

	public Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Seats
	{
		 get { } //Length: 176
	}

	public Lazy<Dictionary`2<VehicleSeatSlotDescription, VehicleSeatDescription>> SeatsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSeatTypeDescription SeatsType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSeatsDescription(string id, int index, VehicleSeatTypeDescription seatsType, Lazy<Dictionary`2<VehicleSeatSlotDescription, VehicleSeatDescription>> seatsLazy) { }

	public Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> get_Seats() { }

	[CompilerGenerated]
	public Lazy<Dictionary`2<VehicleSeatSlotDescription, VehicleSeatDescription>> get_SeatsLazy() { }

	[CompilerGenerated]
	public VehicleSeatTypeDescription get_SeatsType() { }

	public VehicleSeatSlotDescription GetDriverSlot() { }

}

