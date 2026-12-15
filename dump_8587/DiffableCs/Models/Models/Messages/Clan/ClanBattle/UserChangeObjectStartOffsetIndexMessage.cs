namespace Models.Messages.Clan.ClanBattle;

public class UserChangeObjectStartOffsetIndexMessage : Message
{
	private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _objectType; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _startOffsetIndex; //Field offset: 0x28

	public ClanConquestObjectTypeDescription ObjectType
	{
		 get { } //Length: 70
	}

	public int StartOffsetIndex
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UserChangeObjectStartOffsetIndexMessage(ClanConquestObjectTypeDescription objectType, int startOffsetIndex) { }

	public UserChangeObjectStartOffsetIndexMessage() { }

	public ClanConquestObjectTypeDescription get_ObjectType() { }

	public int get_StartOffsetIndex() { }

	public virtual string get_Type() { }

}

