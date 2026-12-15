namespace Game.Global.VoiceChat;

public class VoiceChatRoomParticipantModel
{
	[CompilerGenerated]
	private readonly ProductUserId <ProductUserId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ProductUserIdString>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsMuted>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsSpeaking>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private readonly AudioInputBuffer <AudioBuffer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <LastActiveSpeakingTs>k__BackingField; //Field offset: 0x30

	public AudioInputBuffer AudioBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsMuted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSpeaking
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long LastActiveSpeakingTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ProductUserId ProductUserId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ProductUserIdString
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VoiceChatRoomParticipantModel(ProductUserId productUserId) { }

	[CompilerGenerated]
	public AudioInputBuffer get_AudioBuffer() { }

	[CompilerGenerated]
	public bool get_IsMuted() { }

	[CompilerGenerated]
	public bool get_IsSpeaking() { }

	[CompilerGenerated]
	public long get_LastActiveSpeakingTs() { }

	[CompilerGenerated]
	public ProductUserId get_ProductUserId() { }

	[CompilerGenerated]
	public string get_ProductUserIdString() { }

	[CompilerGenerated]
	public void set_IsMuted(bool value) { }

	[CompilerGenerated]
	public void set_IsSpeaking(bool value) { }

	[CompilerGenerated]
	public void set_LastActiveSpeakingTs(long value) { }

}

