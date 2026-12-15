namespace Models.Messages;

public class CheatSetBankAccountMessage : Message
{
	private readonly IPrimitiveData<Boolean> _bankAccount; //Field offset: 0x20

	public bool BankAccount
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetBankAccountMessage(bool bankAccount) { }

	public CheatSetBankAccountMessage() { }

	public bool get_BankAccount() { }

	public virtual string get_Type() { }

}

