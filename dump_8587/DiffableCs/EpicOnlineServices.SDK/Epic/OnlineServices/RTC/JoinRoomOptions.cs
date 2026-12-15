namespace Epic.OnlineServices.RTC;

public struct JoinRoomOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <RoomName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String <ClientBaseUrl>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <ParticipantToken>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProductUserId <ParticipantId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private JoinRoomFlags <Flags>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <ManualAudioInputEnabled>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <ManualAudioOutputEnabled>k__BackingField; //Field offset: 0x2D

	public Utf8String ClientBaseUrl
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public JoinRoomFlags Flags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool ManualAudioInputEnabled
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool ManualAudioOutputEnabled
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId ParticipantId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ParticipantToken
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String RoomName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ClientBaseUrl() { }

	[CompilerGenerated]
	[IsReadOnly]
	public JoinRoomFlags get_Flags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_ManualAudioInputEnabled() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_ManualAudioOutputEnabled() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_ParticipantId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ParticipantToken() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_RoomName() { }

	[CompilerGenerated]
	public void set_ClientBaseUrl(Utf8String value) { }

	[CompilerGenerated]
	public void set_Flags(JoinRoomFlags value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ManualAudioInputEnabled(bool value) { }

	[CompilerGenerated]
	public void set_ManualAudioOutputEnabled(bool value) { }

	[CompilerGenerated]
	public void set_ParticipantId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_ParticipantToken(Utf8String value) { }

	[CompilerGenerated]
	public void set_RoomName(Utf8String value) { }

}

