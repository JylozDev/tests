namespace Models.Messages.Settlement;

public class GarageSwapPlotCarWithInventoryMessage : GarageSwapPlotVehicleWithInventoryMessage<PlotCarSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageSwapPlotCarWithInventoryMessage(int entityId, PlotCarSlotDescription vehicleSlot, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot) { }

	public GarageSwapPlotCarWithInventoryMessage() { }

	public virtual string get_Type() { }

}

