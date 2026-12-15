namespace Models.Models.CharacterSpawnedVehicle;

public class CharacterSpawnedVehicleModel
{
	private readonly IPrimitiveData<CarDescription> _car; //Field offset: 0x10
	private readonly IPrimitiveData<HelicopterDescription> _helicopter; //Field offset: 0x18
	private readonly IPrimitiveData<Boolean> _isRented; //Field offset: 0x20

	public bool IsRented
	{
		 get { } //Length: 70
	}

	public CharacterSpawnedVehicleModel(CharacterSpawnedVehicleData data) { }

	public bool get_IsRented() { }

	public bool HasSpawnedVehicle() { }

	public void SetSpawnedCar(CarDescription car, bool isRented) { }

	public void SetSpawnedHelicopter(HelicopterDescription helicopter, bool isRented) { }

	public void SetSpawnedVehicle(CarDescription car, HelicopterDescription helicopter, bool isRented) { }

	public bool TryGetSpawnedCar(out CarDescription car) { }

	public bool TryGetSpawnedHelicopter(out HelicopterDescription helicopter) { }

	public void UnsetSpawnedVehicle() { }

}

