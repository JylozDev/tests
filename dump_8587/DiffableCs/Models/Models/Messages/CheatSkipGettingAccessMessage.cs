namespace Models.Messages;

public class CheatSkipGettingAccessMessage : Message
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

	public CheatSkipGettingAccessMessage(int entityId) { }

	public CheatSkipGettingAccessMessage() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

