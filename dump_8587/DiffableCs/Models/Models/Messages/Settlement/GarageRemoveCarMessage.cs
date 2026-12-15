namespace Models.Messages.Settlement;

public class GarageRemoveCarMessage : GarageVehicleInventoryMessage<PlotCarSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageRemoveCarMessage(int entityId, InventorySlotDescription inventorySlotDescription, PlotCarSlotDescription slotDescription) { }

	public GarageRemoveCarMessage() { }

	public virtual string get_Type() { }

}

