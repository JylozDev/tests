namespace Models.Messages.Inventory;

public class SubscribeEntityMessage : Message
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

	public SubscribeEntityMessage(int entityId) { }

	public SubscribeEntityMessage() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

