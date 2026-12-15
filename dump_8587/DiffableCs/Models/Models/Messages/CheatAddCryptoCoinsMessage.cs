namespace Models.Messages;

public class CheatAddCryptoCoinsMessage : Message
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

	public CheatAddCryptoCoinsMessage(int amount) { }

	public CheatAddCryptoCoinsMessage() { }

	public int get_Amount() { }

	public virtual string get_Type() { }

}

