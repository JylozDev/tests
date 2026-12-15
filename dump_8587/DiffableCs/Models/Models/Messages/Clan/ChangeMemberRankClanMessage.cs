namespace Models.Messages.Clan;

public class ChangeMemberRankClanMessage : Message
{
	private readonly IPrimitiveData<Int64> _memberPublicId; //Field offset: 0x20
	private readonly IPrimitiveData<ClanRankDescription> _rankDescription; //Field offset: 0x28

	public long MemberPublicId
	{
		 get { } //Length: 70
	}

	public ClanRankDescription RankDescription
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ChangeMemberRankClanMessage(long publicId, ClanRankDescription rankDescription) { }

	public ChangeMemberRankClanMessage() { }

	public long get_MemberPublicId() { }

	public ClanRankDescription get_RankDescription() { }

	public virtual string get_Type() { }

}

