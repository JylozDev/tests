namespace Models.Messages;

public class SpawnHelicopterMessage : SpawnVehicleMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SpawnHelicopterMessage(int entityId) { }

	public SpawnHelicopterMessage() { }

	public virtual string get_Type() { }

}

