namespace Models.Messages.Vehicle.Car;

public class OpenPlotCarUpgradesHolderMessage : CarUpgradesHolderMessage
{

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public OpenPlotCarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType) { }

	public OpenPlotCarUpgradesHolderMessage() { }

	public virtual string get_Type() { }

}

