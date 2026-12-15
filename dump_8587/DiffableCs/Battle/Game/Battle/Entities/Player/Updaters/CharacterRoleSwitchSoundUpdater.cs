namespace Game.Battle.Entities.Player.Updaters;

public class CharacterRoleSwitchSoundUpdater : LODUpdater
{
	private readonly BattleCharacterModel _playerServerModel; //Field offset: 0x18
	private readonly CharacterRoleViewDescriptions _characterRoleViewDescriptions; //Field offset: 0x20
	private readonly GameObject[] _soundEmitters; //Field offset: 0x28
	private PlayerRoleDescription _playerRoleDescription; //Field offset: 0x30

	public CharacterRoleSwitchSoundUpdater(BattleCharacterModel playerServerModel, CharacterRoleViewDescriptions characterRoleViewDescriptions, GameObject[] soundEmitters) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

