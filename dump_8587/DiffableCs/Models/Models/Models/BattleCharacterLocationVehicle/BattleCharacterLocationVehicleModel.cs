namespace Models.Models.BattleCharacterLocationVehicle;

public class BattleCharacterLocationVehicleModel
{
	private readonly IPrimitiveData<VehicleTypeDescription> _vehicleType; //Field offset: 0x10

	public bool HasVehicle
	{
		 get { } //Length: 77
	}

	public VehicleTypeDescription VehicleType
	{
		 get { } //Length: 70
	}

	public BattleCharacterLocationVehicleModel(IPrimitiveData<VehicleTypeDescription> vehicleType) { }

	public bool get_HasVehicle() { }

	public VehicleTypeDescription get_VehicleType() { }

	public void Set(VehicleTypeDescription vehicleType) { }

	public void Unset() { }

}

