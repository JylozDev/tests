namespace Models.Models.SelectedVehicles;

[DefaultMember("Item")]
public class SelectedVehiclesModel
{
	private readonly Dictionary<TVehicleSlotDescription, SelectedVehicleModel`1<TVehicle>> _selectedVehicles; //Field offset: 0x0

	public SelectedVehicleModel<TVehicle> Item
	{
		 get { } //Length: 45
	}

	public SelectedVehiclesModel`2(IReferenceMapData<TVehicleSlotDescription, IPrimitiveData`1<TVehicle>> data) { }

	public void Clear() { }

	public SelectedVehicleModel<TVehicle> get_Item(TVehicleSlotDescription slotDescription) { }

}

