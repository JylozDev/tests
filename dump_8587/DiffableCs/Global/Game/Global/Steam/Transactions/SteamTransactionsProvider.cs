namespace Game.Global.Steam.Transactions;

public class SteamTransactionsProvider : IUpdater, IDisposable
{
	private readonly SteamModel _model; //Field offset: 0x10
	private Callback<MicroTxnAuthorizationResponse_t> _microTxnAuthorizationResponse; //Field offset: 0x18

	public SteamTransactionsProvider(SteamModel model) { }

	public override void Dispose() { }

	private void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t pCallback) { }

	public override void Update() { }

}

