namespace Models.Messages.Settlement;

public class GarageAddHelicopterMessage : GarageVehicleInventoryMessage<PlotHelicopterSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageAddHelicopterMessage(int entityId, InventorySlotDescription inventorySlotDescription, PlotHelicopterSlotDescription slotDescription) { }

	public GarageAddHelicopterMessage() { }

	public virtual string get_Type() { }

}

