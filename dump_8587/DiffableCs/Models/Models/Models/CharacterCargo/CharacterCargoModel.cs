namespace Models.Models.CharacterCargo;

public class CharacterCargoModel
{
	private readonly CargoData _data; //Field offset: 0x10

	public CargoDescription Cargo
	{
		 get { } //Length: 79
	}

	public int CumulativePoints
	{
		 get { } //Length: 79
	}

	public bool HasCargo
	{
		 get { } //Length: 92
	}

	public CharacterCargoModel(CargoData data) { }

	public CargoDescription get_Cargo() { }

	public int get_CumulativePoints() { }

	public bool get_HasCargo() { }

	public void Set(CargoDescription cargoDescription, int cumulativePoints) { }

	public void Unset() { }

}

