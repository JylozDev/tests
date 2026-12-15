namespace Models.Messages.Settlement;

public class GarageSwapCarsMessage : GarageSwapVehiclesMessage<PlotCarSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageSwapCarsMessage(int entityId, PlotCarSlotDescription first, PlotCarSlotDescription second) { }

	public GarageSwapCarsMessage() { }

	public virtual string get_Type() { }

}

