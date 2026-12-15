namespace Models.Messages;

public class CargoExchangerRewardMessage : Message
{
	private readonly BattleEntityIdData _entityId; //Field offset: 0x20

	public int EntityId
	{
		 get { } //Length: 60
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CargoExchangerRewardMessage(int entityId) { }

	public CargoExchangerRewardMessage() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

