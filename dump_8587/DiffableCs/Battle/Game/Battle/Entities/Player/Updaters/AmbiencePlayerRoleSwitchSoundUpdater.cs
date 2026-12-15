namespace Game.Battle.Entities.Player.Updaters;

public class AmbiencePlayerRoleSwitchSoundUpdater : IUpdater
{
	private readonly BattleCharacterModel _playerServerModel; //Field offset: 0x10
	private readonly CharacterRoleViewDescriptions _characterRoleViewDescriptions; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private PlayerRoleDescription _playerRoleDescription; //Field offset: 0x28

	public AmbiencePlayerRoleSwitchSoundUpdater(BattleCharacterModel playerServerModel, CharacterRoleViewDescriptions characterRoleViewDescriptions, GameObject soundEmitter) { }

	public override void Update() { }

}

