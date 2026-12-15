namespace Models.Messages.Vehicle.Car;

public class PlotRentCarMessage : Message
{
	private readonly BattleEntityIdData _garageEntityId; //Field offset: 0x20

	public int GarageEntityId
	{
		 get { } //Length: 60
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public PlotRentCarMessage(int garageEntityId) { }

	public PlotRentCarMessage() { }

	public int get_GarageEntityId() { }

	public virtual string get_Type() { }

}

