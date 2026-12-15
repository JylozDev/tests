namespace Models.Messages;

public class CheatSetMoneyWorkbenchPoopPileCountMessage : Message
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _count; //Field offset: 0x28

	public int Count
	{
		 get { } //Length: 70
	}

	public int EntityId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetMoneyWorkbenchPoopPileCountMessage(int entityId, int count) { }

	public CheatSetMoneyWorkbenchPoopPileCountMessage() { }

	public int get_Count() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

