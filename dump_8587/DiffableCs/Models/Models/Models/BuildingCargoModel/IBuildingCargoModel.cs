namespace Models.Models.BuildingCargoModel;

public interface IBuildingCargoModel
{

	public bool CanTake
	{
		 get { } //Length: 0
	}

	public CargoDescription Cargo
	{
		 get { } //Length: 0
	}

	public Vector3 Position
	{
		 get { } //Length: 0
	}

	public bool get_CanTake() { }

	public CargoDescription get_Cargo() { }

	public Vector3 get_Position() { }

	public void Take() { }

}

