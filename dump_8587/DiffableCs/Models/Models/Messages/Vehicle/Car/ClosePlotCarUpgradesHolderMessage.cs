namespace Models.Messages.Vehicle.Car;

public class ClosePlotCarUpgradesHolderMessage : CarUpgradesHolderMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ClosePlotCarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType) { }

	public ClosePlotCarUpgradesHolderMessage() { }

	public virtual string get_Type() { }

}

