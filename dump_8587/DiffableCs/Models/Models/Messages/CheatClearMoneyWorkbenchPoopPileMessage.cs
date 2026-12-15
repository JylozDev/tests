namespace Models.Messages;

public class CheatClearMoneyWorkbenchPoopPileMessage : Message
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

	public CheatClearMoneyWorkbenchPoopPileMessage(int entityId) { }

	public CheatClearMoneyWorkbenchPoopPileMessage() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

