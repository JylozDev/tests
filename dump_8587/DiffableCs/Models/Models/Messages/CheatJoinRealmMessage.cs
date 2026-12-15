namespace Models.Messages;

public class CheatJoinRealmMessage : Message
{
	private readonly IPrimitiveData<Int32> _realmId; //Field offset: 0x20
	private readonly IPrimitiveData<RealmTypeDescription> _realmType; //Field offset: 0x28

	public int RealmId
	{
		 get { } //Length: 70
	}

	public RealmTypeDescription RealmType
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatJoinRealmMessage(int realmId, RealmTypeDescription realmType) { }

	public CheatJoinRealmMessage() { }

	public int get_RealmId() { }

	public RealmTypeDescription get_RealmType() { }

	public virtual string get_Type() { }

}

