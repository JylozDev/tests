namespace Models.Models.CollectionTableReward;

public class CollectionTableRewardModel
{
	private readonly IPrimitiveData<CargoDescription> _data; //Field offset: 0x10

	public CargoDescription CargoDescription
	{
		 get { } //Length: 181
	}

	public bool HasCargo
	{
		 get { } //Length: 176
	}

	public CollectionTableRewardModel(IPrimitiveData<CargoDescription> data) { }

	public CargoDescription get_CargoDescription() { }

	public bool get_HasCargo() { }

	public void SetCargo(CargoDescription description) { }

	public void UnsetCargo() { }

}

