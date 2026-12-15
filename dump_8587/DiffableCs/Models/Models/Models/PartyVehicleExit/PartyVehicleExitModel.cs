namespace Models.Models.PartyVehicleExit;

public class PartyVehicleExitModel
{
	private readonly PartyVehicleExitData _data; //Field offset: 0x10

	public IData ReplicationData
	{
		 get { } //Length: 5
	}

	public bool UsePartyVehicleEnter
	{
		 get { } //Length: 79
	}

	public long VehicleCharacterPublicId
	{
		 get { } //Length: 79
	}

	public VehicleSeatSlotDescription VehicleSeatSlot
	{
		 get { } //Length: 195
	}

	public PartyVehicleExitModel() { }

	public IData get_ReplicationData() { }

	public bool get_UsePartyVehicleEnter() { }

	public long get_VehicleCharacterPublicId() { }

	public VehicleSeatSlotDescription get_VehicleSeatSlot() { }

	public void Set(long vehicleCharacterPublicId, VehicleSeatSlotDescription vehicleSeatSlot) { }

	private void Set(bool usePartyVehicleEnter, long vehicleCharacterPublicId, VehicleSeatSlotDescription vehicleSeatSlot) { }

	public void Unset() { }

}

