namespace Models.Models.VehicleSeats;

public class VehicleSeatsModel
{
	private readonly ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> _data; //Field offset: 0x10
	private readonly Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> _description; //Field offset: 0x18
	private readonly VehicleTransformModel _transform; //Field offset: 0x20
	[CompilerGenerated]
	private readonly VehicleSeatTypeDescription <Type>k__BackingField; //Field offset: 0x28

	public Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> Description
	{
		 get { } //Length: 5
	}

	public VehicleSeatTypeDescription Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSeatsModel(ReferenceMapData<VehicleSeatSlotDescription, VehicleSeatData> data, VehicleSeatTypeDescription type, Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> description, VehicleTransformModel transform) { }

	public void CalculateSeatWorldPosition(VehicleSeatSlotDescription slot, out Vector3 seatWorldPosition, out Quaternion seatWorldOrientation) { }

	public bool CheckSlotOccupied(VehicleSeatSlotDescription slot) { }

	public void FreeSlot(VehicleSeatSlotDescription slot) { }

	public Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> get_Description() { }

	[CompilerGenerated]
	public VehicleSeatTypeDescription get_Type() { }

	public VehicleSeatSlotDescription GetDriverSeatSlot() { }

	public VehicleSeatSlotDescription GetFreePassengerSeatSlot() { }

	public VehicleSeatSlotDescription GetFreeSeatSlotWithDriverPriority() { }

	public VehicleSeatDescription GetSeatSlotDescription(VehicleSeatSlotDescription slot) { }

	public bool IsHaveFreeSlots() { }

	public void OccupySlot(VehicleSeatSlotDescription slot, int entityId) { }

	public bool TryGetSlotEntityId(VehicleSeatSlotDescription slot, out int entityId) { }

}

