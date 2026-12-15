namespace Epic.OnlineServices.AntiCheatClient;

public struct RegisterPeerOptions
{
	[CompilerGenerated]
	private IntPtr <PeerHandle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AntiCheatCommonClientType <ClientType>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private AntiCheatCommonClientPlatform <ClientPlatform>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private uint <AuthenticationTimeout>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <AccountId_DEPRECATED>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Utf8String <IpAddress>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ProductUserId <PeerProductUserId>k__BackingField; //Field offset: 0x28

	public Utf8String AccountId_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public uint AuthenticationTimeout
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AntiCheatCommonClientPlatform ClientPlatform
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AntiCheatCommonClientType ClientType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String IpAddress
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IntPtr PeerHandle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProductUserId PeerProductUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_AccountId_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_AuthenticationTimeout() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientPlatform get_ClientPlatform() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AntiCheatCommonClientType get_ClientType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_IpAddress() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_PeerHandle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_PeerProductUserId() { }

	[CompilerGenerated]
	public void set_AccountId_DEPRECATED(Utf8String value) { }

	[CompilerGenerated]
	public void set_AuthenticationTimeout(uint value) { }

	[CompilerGenerated]
	public void set_ClientPlatform(AntiCheatCommonClientPlatform value) { }

	[CompilerGenerated]
	public void set_ClientType(AntiCheatCommonClientType value) { }

	[CompilerGenerated]
	public void set_IpAddress(Utf8String value) { }

	[CompilerGenerated]
	public void set_PeerHandle(IntPtr value) { }

	[CompilerGenerated]
	public void set_PeerProductUserId(ProductUserId value) { }

}

