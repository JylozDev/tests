namespace Models.Messages.Settlement;

public class GarageUnsetCarMessage : GarageUnsetVehicleMessage<PlotCarSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageUnsetCarMessage(int entityId, PlotCarSlotDescription slot) { }

	public GarageUnsetCarMessage() { }

	public virtual string get_Type() { }

}

