namespace Models.Models.InVehicle;

public class InVehicleModel
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x10
	private readonly IPrimitiveData<VehicleSeatSlotDescription> _seatSlot; //Field offset: 0x18
	private readonly IPrimitiveData<VehicleTypeDescription> _vehicleType; //Field offset: 0x20

	public int EntityId
	{
		 get { } //Length: 70
	}

	public bool IsInsideVehicle
	{
		 get { } //Length: 76
	}

	public VehicleSeatSlotDescription SeatSlot
	{
		 get { } //Length: 181
	}

	public InVehicleModel(IPrimitiveData<Int32> entityId, IPrimitiveData<VehicleSeatSlotDescription> seatSlot, IPrimitiveData<VehicleTypeDescription> vehicleType) { }

	public void ChangeSeat(VehicleSeatSlotDescription newSeatSlot) { }

	public void Clear() { }

	public int get_EntityId() { }

	public bool get_IsInsideVehicle() { }

	public VehicleSeatSlotDescription get_SeatSlot() { }

	public void Set(int entityId, VehicleSeatSlotDescription seatSlot, VehicleTypeDescription vehicleType) { }

}

