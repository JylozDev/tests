namespace Models.Messages.Clan;

public class UserClanTransferCoinsMessage : Message
{
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x20

	public int Amount
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UserClanTransferCoinsMessage(int amount) { }

	public UserClanTransferCoinsMessage() { }

	public int get_Amount() { }

	public virtual string get_Type() { }

}

