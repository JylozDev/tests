namespace Models.Messages.Vehicle.Car;

public class OpenCarUpgradesHolderMessage : CarUpgradesHolderMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public OpenCarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType) { }

	public OpenCarUpgradesHolderMessage() { }

	public virtual string get_Type() { }

}

