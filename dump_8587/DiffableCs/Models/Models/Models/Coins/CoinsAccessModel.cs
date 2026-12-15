namespace Models.Models.Coins;

public class CoinsAccessModel
{
	private readonly IPrimitiveData<Boolean> _bankAccount; //Field offset: 0x10

	public bool HasAccess
	{
		 get { } //Length: 70
	}

	public bool HasBankAccount
	{
		 get { } //Length: 70
	}

	public CoinsAccessModel(IPrimitiveData<Boolean> bankAccount) { }

	public void AddBankAccount() { }

	public void Clear() { }

	public bool get_HasAccess() { }

	public bool get_HasBankAccount() { }

	public void RemoveAccount() { }

}

