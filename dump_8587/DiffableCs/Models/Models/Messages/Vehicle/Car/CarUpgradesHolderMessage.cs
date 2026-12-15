namespace Models.Messages.Vehicle.Car;

public abstract class CarUpgradesHolderMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<CarUpgradesHolderTypeDescription> _holderType; //Field offset: 0x28

	public int EntityId
	{
		 get { } //Length: 70
	}

	public CarUpgradesHolderTypeDescription HolderType
	{
		 get { } //Length: 181
	}

	protected CarUpgradesHolderMessage(int entityId, CarUpgradesHolderTypeDescription holderType) { }

	protected CarUpgradesHolderMessage() { }

	public int get_EntityId() { }

	public CarUpgradesHolderTypeDescription get_HolderType() { }

}

