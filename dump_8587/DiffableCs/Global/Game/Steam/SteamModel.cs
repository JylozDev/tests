namespace Game.Steam;

public class SteamModel
{
	[CompilerGenerated]
	private bool <Initialized>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <HasOverlay>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private string <SteamNickname>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <AppId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ulong <SteamId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <IpCountry>k__BackingField; //Field offset: 0x30
	public readonly Queue<SteamTransactionResponse> MicroTxnResponses; //Field offset: 0x38
	public readonly List<SteamFriend> Friends; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Region", "RealmId"})]
	public readonly Dictionary<ValueTuple`2<String, Int32>, List`1<SteamFriend>> FriendsByRealm; //Field offset: 0x48
	[CompilerGenerated]
	private int <FriendsVersion>k__BackingField; //Field offset: 0x50

	public uint AppId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int FriendsVersion
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool HasOverlay
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool Initialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string IpCountry
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ulong SteamId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public string SteamNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SteamModel() { }

	[CompilerGenerated]
	public uint get_AppId() { }

	[CompilerGenerated]
	public int get_FriendsVersion() { }

	[CompilerGenerated]
	public bool get_HasOverlay() { }

	[CompilerGenerated]
	public bool get_Initialized() { }

	[CompilerGenerated]
	public string get_IpCountry() { }

	[CompilerGenerated]
	public ulong get_SteamId() { }

	[CompilerGenerated]
	public string get_SteamNickname() { }

	[CompilerGenerated]
	public void set_AppId(uint value) { }

	[CompilerGenerated]
	public void set_FriendsVersion(int value) { }

	[CompilerGenerated]
	public void set_HasOverlay(bool value) { }

	[CompilerGenerated]
	public void set_Initialized(bool value) { }

	[CompilerGenerated]
	public void set_IpCountry(string value) { }

	[CompilerGenerated]
	public void set_SteamId(ulong value) { }

	[CompilerGenerated]
	public void set_SteamNickname(string value) { }

}

