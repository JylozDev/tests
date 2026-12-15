namespace Models.Messages;

public class SpawnCarMessage : SpawnVehicleMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SpawnCarMessage(int entityId) { }

	public SpawnCarMessage() { }

	public virtual string get_Type() { }

}

