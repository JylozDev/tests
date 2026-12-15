namespace Models.Messages.Vehicle.Car;

public class RentCarMessage : Message
{
	private readonly BattleEntityIdData _vehicleSpawnerEntityId; //Field offset: 0x20

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public int VehicleSpawnerEntityId
	{
		 get { } //Length: 60
	}

	public RentCarMessage(int vehicleSpawnerEntityId) { }

	public RentCarMessage() { }

	public virtual string get_Type() { }

	public int get_VehicleSpawnerEntityId() { }

}

