namespace Models.Messages.FindRealmById;

public class FindRealmByIdMessage : Message
{
	private readonly IPrimitiveData<Int32> _realmId; //Field offset: 0x20

	public int RealmId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FindRealmByIdMessage(int realmId) { }

	public FindRealmByIdMessage() { }

	public int get_RealmId() { }

	public virtual string get_Type() { }

}

