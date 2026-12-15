namespace Models.Messages.Party;

public class ChangeLeaderPartyMessage : Message
{
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20

	public long PublicId
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ChangeLeaderPartyMessage(long publicId) { }

	public ChangeLeaderPartyMessage() { }

	public long get_PublicId() { }

	public virtual string get_Type() { }

}

