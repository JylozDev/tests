namespace Models.Messages.Settlement;

public class GarageUnsetHelicopterMessage : GarageUnsetVehicleMessage<PlotHelicopterSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageUnsetHelicopterMessage(int entityId, PlotHelicopterSlotDescription slot) { }

	public GarageUnsetHelicopterMessage() { }

	public virtual string get_Type() { }

}

