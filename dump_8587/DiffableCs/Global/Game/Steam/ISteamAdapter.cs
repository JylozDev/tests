namespace Game.Steam;

public interface ISteamAdapter : IUpdater, IDisposable
{

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Region", "RealmId"})]
	public Dictionary<ValueTuple`2<String, Int32>, List`1<SteamFriend>> FriendsByRealm
	{
		 get { } //Length: 0
	}

	public int FriendsVersion
	{
		 get { } //Length: 0
	}

	public bool HasMicroTxnResponse
	{
		 get { } //Length: 0
	}

	public bool HasOverlay
	{
		 get { } //Length: 0
	}

	public bool Initialized
	{
		 get { } //Length: 0
	}

	public string IpCountry
	{
		 get { } //Length: 0
	}

	public bool IsMicroTxnAuthorized
	{
		 get { } //Length: 0
	}

	public bool IsOverlayEnabled
	{
		 get { } //Length: 0
	}

	public ulong MicroTxnOrderId
	{
		 get { } //Length: 0
	}

	public uint SteamAppId
	{
		 get { } //Length: 0
	}

	public ulong SteamId
	{
		 get { } //Length: 0
	}

	public string SteamNickname
	{
		 get { } //Length: 0
	}

	public void DequeueMicroTxnResponse() { }

	public Dictionary<ValueTuple`2<String, Int32>, List`1<SteamFriend>> get_FriendsByRealm() { }

	public int get_FriendsVersion() { }

	public bool get_HasMicroTxnResponse() { }

	public bool get_HasOverlay() { }

	public bool get_Initialized() { }

	public string get_IpCountry() { }

	public bool get_IsMicroTxnAuthorized() { }

	public bool get_IsOverlayEnabled() { }

	public ulong get_MicroTxnOrderId() { }

	public uint get_SteamAppId() { }

	public ulong get_SteamId() { }

	public string get_SteamNickname() { }

	public void SetPublicId(string publicId) { }

	public void SetRealm(string region, int realmId) { }

	public bool TryInitialize(out string error) { }

}

