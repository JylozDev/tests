namespace Models.Messages;

public class CheatCreateRealmMessage : Message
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

	public CheatCreateRealmMessage(RealmTypeDescription realmType) { }

	public CheatCreateRealmMessage() { }

	public RealmTypeDescription get_RealmType() { }

	public virtual string get_Type() { }

}

