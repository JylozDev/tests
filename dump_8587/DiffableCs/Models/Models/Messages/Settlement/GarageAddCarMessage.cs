namespace Models.Messages.Settlement;

public class GarageAddCarMessage : GarageVehicleInventoryMessage<PlotCarSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageAddCarMessage(int entityId, InventorySlotDescription inventorySlotDescription, PlotCarSlotDescription slotDescription) { }

	public GarageAddCarMessage() { }

	public virtual string get_Type() { }

}

