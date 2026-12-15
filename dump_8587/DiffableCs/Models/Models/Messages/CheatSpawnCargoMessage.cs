namespace Models.Messages;

public class CheatSpawnCargoMessage : Message
{
	private readonly IPrimitiveData<CargoDescription> _cargo; //Field offset: 0x20
	private readonly CargoCumulativePointsData _cumulativePoints; //Field offset: 0x28

	public CargoDescription Cargo
	{
		 get { } //Length: 70
	}

	public int CumulativePoints
	{
		 get { } //Length: 60
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSpawnCargoMessage(CargoDescription cargo, int cumulativePoints = 0) { }

	public CheatSpawnCargoMessage() { }

	public CargoDescription get_Cargo() { }

	public int get_CumulativePoints() { }

	public virtual string get_Type() { }

}

