namespace Game.Global.VoiceChat;

public abstract class VoiceChatRoomModel
{
	[CompilerGenerated]
	private readonly string <RoomName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <HasActiveInput>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <HasInputBlock>k__BackingField; //Field offset: 0x19
	public readonly VoiceChatRoomNotificationsModel NotificationsModel; //Field offset: 0x20
	public readonly VoiceChatRoomCredentialsModel Credentials; //Field offset: 0x28
	public readonly VoiceChatRoomConnectionModel ConnectionModel; //Field offset: 0x30
	public readonly VoiceChatParticipantsModel ParticipantsModel; //Field offset: 0x38

	public bool HasActiveInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool HasInputBlock
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string RoomName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected VoiceChatRoomModel(string roomName) { }

	public abstract VoiceChatRoomParticipantModel CreateParticipantModel(ProductUserId productUserId) { }

	[CompilerGenerated]
	public bool get_HasActiveInput() { }

	[CompilerGenerated]
	public bool get_HasInputBlock() { }

	[CompilerGenerated]
	public string get_RoomName() { }

	[CompilerGenerated]
	public void set_HasActiveInput(bool value) { }

	[CompilerGenerated]
	public void set_HasInputBlock(bool value) { }

}

