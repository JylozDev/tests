namespace Models.Messages.Vehicle.Car;

public class CloseCarUpgradesHolderMessage : CarUpgradesHolderMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CloseCarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType) { }

	public CloseCarUpgradesHolderMessage() { }

	public virtual string get_Type() { }

}

