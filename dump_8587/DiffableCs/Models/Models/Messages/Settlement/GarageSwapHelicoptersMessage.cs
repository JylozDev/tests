namespace Models.Messages.Settlement;

public class GarageSwapHelicoptersMessage : GarageSwapVehiclesMessage<PlotHelicopterSlotDescription>
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public GarageSwapHelicoptersMessage(int entityId, PlotHelicopterSlotDescription first, PlotHelicopterSlotDescription second) { }

	public GarageSwapHelicoptersMessage() { }

	public virtual string get_Type() { }

}

