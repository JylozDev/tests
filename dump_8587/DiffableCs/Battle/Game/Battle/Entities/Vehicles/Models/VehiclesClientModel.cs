namespace Game.Battle.Entities.Vehicles.Models;

[DefaultMember("Item")]
public class VehiclesClientModel
{
	private readonly Dictionary<Int32, VehicleClientModel> _vehicles; //Field offset: 0x10

	public VehicleClientModel Item
	{
		 get { } //Length: 81
	}

	public ValueCollection<Int32, VehicleClientModel> Values
	{
		 get { } //Length: 68
	}

	public VehiclesClientModel() { }

	public void Add(int entityId, VehicleClientModel model) { }

	public VehicleClientModel get_Item(int entityId) { }

	public ValueCollection<Int32, VehicleClientModel> get_Values() { }

	public void Remove(int entityId) { }

	public bool TryGet(int entityId, out VehicleClientModel model) { }

}

