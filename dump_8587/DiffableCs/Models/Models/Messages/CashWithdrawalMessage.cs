namespace Models.Messages;

public class CashWithdrawalMessage : Message
{
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x28

	public int Amount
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

	public CashWithdrawalMessage(int entityId, int amount) { }

	public CashWithdrawalMessage() { }

	public int get_Amount() { }

	public int get_EntityId() { }

	public virtual string get_Type() { }

}

