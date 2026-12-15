namespace Models.Messages.Clan;

public class UserChangeLeaderClanMessage : Message
{
	private readonly IPrimitiveData<Int64> _memberPublicId; //Field offset: 0x20

	public long MemberPublicId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UserChangeLeaderClanMessage(long publicId) { }

	public UserChangeLeaderClanMessage() { }

	public long get_MemberPublicId() { }

	public virtual string get_Type() { }

}

