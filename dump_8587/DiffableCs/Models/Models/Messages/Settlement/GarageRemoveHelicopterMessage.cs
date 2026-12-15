namespace Models.Messages.Settlement;

public class GarageRemoveHelicopterMessage : GarageVehicleInventoryMessage<PlotHelicopterSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageRemoveHelicopterMessage(int entityId, InventorySlotDescription inventorySlotDescription, PlotHelicopterSlotDescription slotDescription) { }

	public GarageRemoveHelicopterMessage() { }

	public virtual string get_Type() { }

}

