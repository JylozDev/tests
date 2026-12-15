namespace Game.Network;

public class UserBanCheckUpdater : IUpdater
{
	private readonly UserClientData _userData; //Field offset: 0x10
	private readonly GameErrorHandler _gameErrorHandler; //Field offset: 0x18
	private readonly RoomConnectionInfo _userConnectionInfo; //Field offset: 0x20
	private readonly InitedModel _userInitedModel; //Field offset: 0x28
	private readonly ISetNow _userNow; //Field offset: 0x30
	private readonly GameConfig _gameConfig; //Field offset: 0x38

	public UserBanCheckUpdater(GameModel model, UserClientData userData, GameErrorHandler gameErrorHandler, GameConfig gameConfig) { }

	public override void Update() { }

}

