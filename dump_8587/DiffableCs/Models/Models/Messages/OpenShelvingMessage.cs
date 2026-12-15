namespace Models.Messages;

public class OpenShelvingMessage : Message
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

	public OpenShelvingMessage(int entityId) { }

	public OpenShelvingMessage() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

