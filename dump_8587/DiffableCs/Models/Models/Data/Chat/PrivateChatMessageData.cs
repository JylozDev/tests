namespace Models.Data.Chat;

public class PrivateChatMessageData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <Ts>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PublicId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <Message>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<String> Message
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

	public PrivateChatMessageData() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Message() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PublicId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_Ts() { }

}

