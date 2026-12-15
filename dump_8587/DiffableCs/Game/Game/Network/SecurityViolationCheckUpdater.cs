namespace Game.Network;

public class SecurityViolationCheckUpdater : IUpdater
{
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x10
	private readonly EosAntiCheatModel _eosAntiCheatModel; //Field offset: 0x18
	private readonly GameErrorHandler _gameErrorHandler; //Field offset: 0x20

	public SecurityViolationCheckUpdater(GameModel model, GameErrorHandler gameErrorHandler) { }

	private void TryReadSecurityViolationDetailsFromDroppedRequests() { }

	public override void Update() { }

}

