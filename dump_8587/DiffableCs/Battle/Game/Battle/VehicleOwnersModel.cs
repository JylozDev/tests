namespace Game.Battle;

public class VehicleOwnersModel
{
	private readonly Dictionary<Int64, Int32> _entityIdByPublicId; //Field offset: 0x10

	public VehicleOwnersModel() { }

	public void AddVehicle(long ownerPublicId, int vehicleEntityId) { }

	public void RemoveVehicle(long ownerPublicId) { }

	public bool TryGet(long publicId, out int vehicleEntityId) { }

}

