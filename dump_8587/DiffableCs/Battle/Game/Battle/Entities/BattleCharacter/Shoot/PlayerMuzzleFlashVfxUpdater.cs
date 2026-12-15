namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class PlayerMuzzleFlashVfxUpdater : IUpdater
{
	private readonly CharacterClientModel _clientModel; //Field offset: 0x10
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x20
	private readonly ParticleSpawnerLate _particleSpawnerLate; //Field offset: 0x28

	public PlayerMuzzleFlashVfxUpdater(PlayerClientModel clientModel, BattleCharacterModel serverModel, SelectedWeaponModel selectedWeaponModel, ParticleSpawnerLate particleSpawnerLate) { }

	public override void Update() { }

}

