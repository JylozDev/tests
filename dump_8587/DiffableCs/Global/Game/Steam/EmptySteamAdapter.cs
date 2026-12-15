namespace Game.Steam;

public class EmptySteamAdapter : ISteamAdapter, IUpdater, IDisposable
{
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Region", "RealmId"})]
	private readonly Dictionary<ValueTuple`2<String, Int32>, List`1<SteamFriend>> <FriendsByRealm>k__BackingField; //Field offset: 0x10

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Region", "RealmId"})]
	public override Dictionary<ValueTuple`2<String, Int32>, List`1<SteamFriend>> FriendsByRealm
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int FriendsVersion
	{
		 get { } //Length: 3
	}

	public override bool HasMicroTxnResponse
	{
		 get { } //Length: 3
	}

	public override bool HasOverlay
	{
		 get { } //Length: 3
	}

	public override bool Initialized
	{
		 get { } //Length: 3
	}

	public override string IpCountry
	{
		 get { } //Length: 3
	}

	public override bool IsMicroTxnAuthorized
	{
		 get { } //Length: 3
	}

	public override bool IsOverlayEnabled
	{
		 get { } //Length: 3
	}

	public override ulong MicroTxnOrderId
	{
		 get { } //Length: 3
	}

	public override uint SteamAppId
	{
		 get { } //Length: 3
	}

	public override ulong SteamId
	{
		 get { } //Length: 3
	}

	public override string SteamNickname
	{
		 get { } //Length: 3
	}

	public EmptySteamAdapter() { }

	public override void DequeueMicroTxnResponse() { }

	public override void Dispose() { }

	[CompilerGenerated]
	public override Dictionary<ValueTuple`2<String, Int32>, List`1<SteamFriend>> get_FriendsByRealm() { }

	public override int get_FriendsVersion() { }

	public override bool get_HasMicroTxnResponse() { }

	public override bool get_HasOverlay() { }

	public override bool get_Initialized() { }

	public override string get_IpCountry() { }

	public override bool get_IsMicroTxnAuthorized() { }

	public override bool get_IsOverlayEnabled() { }

	public override ulong get_MicroTxnOrderId() { }

	public override uint get_SteamAppId() { }

	public override ulong get_SteamId() { }

	public override string get_SteamNickname() { }

	public override void SetPublicId(string publicId) { }

	public override void SetRealm(string region, int realmId) { }

	public override bool TryInitialize(out string error) { }

	public override void Update() { }

}

