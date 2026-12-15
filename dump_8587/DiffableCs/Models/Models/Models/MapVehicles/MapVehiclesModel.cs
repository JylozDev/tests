namespace Models.Models.MapVehicles;

public class MapVehiclesModel
{
	private readonly Dictionary<Int32, MapVehicleModel> _models; //Field offset: 0x10
	private readonly Queue<MapVehicleModel> _freeSlots; //Field offset: 0x18

	public MapVehiclesModel(MapVehiclesData mapVehiclesData) { }

	public MapVehicleModel Add(int entityId, VehicleTypeDescription vehicleType) { }

	public bool Contains(int entityId) { }

	public void Remove(int entityId) { }

	public bool TryGet(int entityId, out MapVehicleModel model) { }

}

