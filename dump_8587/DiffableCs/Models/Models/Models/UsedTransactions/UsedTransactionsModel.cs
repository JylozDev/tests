namespace Models.Models.UsedTransactions;

[DefaultMember("Item")]
public class UsedTransactionsModel
{
	private readonly UsedTransactionsData _data; //Field offset: 0x10

	public TransactionDescription Item
	{
		 get { } //Length: 216
	}

	public UsedTransactionsModel(UsedTransactionsData data) { }

	public void Add(string id, TransactionDescription transaction) { }

	public void Clear() { }

	public bool Contains(string id) { }

	public TransactionDescription get_Item(string id) { }

	public Enumerator<String, IPrimitiveData<TransactionDescription>> GetEnumerator() { }

	public void Remove(string id) { }

}

