namespace Models.Data.Chat;

public class ChatMessageData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <Ts>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Name>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Message>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> PublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> Ts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChatMessageData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Message() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Name() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_Ts() { }

}

