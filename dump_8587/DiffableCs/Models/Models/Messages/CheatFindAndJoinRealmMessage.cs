namespace Models.Messages;

public class CheatFindAndJoinRealmMessage : Message
{
	private readonly IPrimitiveData<RealmTypeDescription> _realmType; //Field offset: 0x20

	public RealmTypeDescription RealmType
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatFindAndJoinRealmMessage(RealmTypeDescription realmType) { }

	public CheatFindAndJoinRealmMessage() { }

	public RealmTypeDescription get_RealmType() { }

	public virtual string get_Type() { }

}

