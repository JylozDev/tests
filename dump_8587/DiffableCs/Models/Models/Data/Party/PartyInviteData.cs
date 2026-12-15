namespace Models.Data.Party;

public class PartyInviteData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Nickname>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EndTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Int64> EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyInviteData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Nickname() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

}

