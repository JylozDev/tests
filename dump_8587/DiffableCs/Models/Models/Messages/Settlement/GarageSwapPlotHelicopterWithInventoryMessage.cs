namespace Models.Messages.Settlement;

public class GarageSwapPlotHelicopterWithInventoryMessage : GarageSwapPlotVehicleWithInventoryMessage<PlotHelicopterSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageSwapPlotHelicopterWithInventoryMessage(int entityId, PlotHelicopterSlotDescription vehicleSlot, InventorySlotDescription fromInventorySlot, InventorySlotDescription toInventorySlot) { }

	public GarageSwapPlotHelicopterWithInventoryMessage() { }

	public virtual string get_Type() { }

}

