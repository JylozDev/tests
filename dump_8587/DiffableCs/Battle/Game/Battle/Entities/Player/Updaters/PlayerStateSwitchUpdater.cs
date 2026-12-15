namespace Game.Battle.Entities.Player.Updaters;

public class PlayerStateSwitchUpdater : IUpdater
{
	private readonly BattleCharacterModel _playerServerModel; //Field offset: 0x10
	private readonly PlayerStateViewDescriptions _playerStateViewDescriptions; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private BattleCharacterState _playerState; //Field offset: 0x28

	public PlayerStateSwitchUpdater(BattleCharacterModel playerServerModel, PlayerStateViewDescriptions playerStateViewDescriptions, GameObject soundEmitter) { }

	public override void Update() { }

}

