namespace Models.Data;

public class UserClientPartData : CompositeData
{
	[CompilerGenerated]
	private readonly RegionConnectionData <RegionConnectionData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ConnectRegionCooldownEndTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ServerRestartTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LeaveRegionCooldownTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsRequesting>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly PrivateChatMessagesData <ChatMessages>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SendMessageInChatExpiringResourceTs>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SendMessageInChatExpiringResourceAmount>k__BackingField; //Field offset: 0x58

	public PrivateChatMessagesData ChatMessages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ConnectRegionCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsRequesting
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LeaveRegionCooldownTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RegionConnectionData RegionConnectionData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> SendMessageInChatExpiringResourceAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> SendMessageInChatExpiringResourceTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ServerRestartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UserClientPartData() { }

	[CompilerGenerated]
	public PrivateChatMessagesData get_ChatMessages() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ConnectRegionCooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsRequesting() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LeaveRegionCooldownTs() { }

	[CompilerGenerated]
	public RegionConnectionData get_RegionConnectionData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SendMessageInChatExpiringResourceAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SendMessageInChatExpiringResourceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ServerRestartTs() { }

}

