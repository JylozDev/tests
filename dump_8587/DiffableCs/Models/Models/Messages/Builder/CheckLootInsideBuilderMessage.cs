namespace Models.Messages.Builder;

public class CheckLootInsideBuilderMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20

	public int EntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheckLootInsideBuilderMessage(int entityId) { }

	public CheckLootInsideBuilderMessage() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

