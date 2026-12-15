namespace Game.Steam;

public class SteamworksSteamAdapter : ISteamAdapter, IUpdater, IDisposable
{
	private readonly SteamModel _model; //Field offset: 0x10
	private readonly SteamFriendsProvider _friendsProvider; //Field offset: 0x18
	private readonly SteamTransactionsProvider _transactionsProvider; //Field offset: 0x20
	private Callback<GameOverlayActivated_t> _gameOverlayActivated; //Field offset: 0x28
	private SteamAPIWarningMessageHook_t _warningMessageHook; //Field offset: 0x30

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Region", "RealmId"})]
	public override Dictionary<ValueTuple`2<String, Int32>, List`1<SteamFriend>> FriendsByRealm
	{
		 get { } //Length: 27
	}

	public override int FriendsVersion
	{
		 get { } //Length: 26
	}

	public override bool HasMicroTxnResponse
	{
		 get { } //Length: 73
	}

	public override bool HasOverlay
	{
		 get { } //Length: 27
	}

	public override bool Initialized
	{
		 get { } //Length: 27
	}

	public override string IpCountry
	{
		 get { } //Length: 27
	}

	public override bool IsMicroTxnAuthorized
	{
		 get { } //Length: 88
	}

	public override bool IsOverlayEnabled
	{
		 get { } //Length: 7
	}

	public override ulong MicroTxnOrderId
	{
		 get { } //Length: 88
	}

	public override uint SteamAppId
	{
		 get { } //Length: 26
	}

	public override ulong SteamId
	{
		 get { } //Length: 27
	}

	public override string SteamNickname
	{
		 get { } //Length: 27
	}

	public SteamworksSteamAdapter() { }

	public override void DequeueMicroTxnResponse() { }

	public override void Dispose() { }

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

	private void OnGameOverlayActivated(GameOverlayActivated_t pCallback) { }

	public override void SetPublicId(string publicId) { }

	public override void SetRealm(string region, int realmId) { }

	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	private static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText) { }

	public override bool TryInitialize(out string error) { }

	public override void Update() { }

}

