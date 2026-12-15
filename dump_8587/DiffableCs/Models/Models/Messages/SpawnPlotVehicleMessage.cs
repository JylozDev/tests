namespace Models.Messages;

public class SpawnPlotVehicleMessage : SpawnVehicleMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public SpawnPlotVehicleMessage(int entityId) { }

	public SpawnPlotVehicleMessage() { }

	public virtual string get_Type() { }

}

