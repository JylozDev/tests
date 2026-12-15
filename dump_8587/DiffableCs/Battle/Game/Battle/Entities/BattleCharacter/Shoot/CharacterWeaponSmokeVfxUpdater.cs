namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class CharacterWeaponSmokeVfxUpdater : LODUpdater
{
	private readonly CharacterClientModel _characterClientModel; //Field offset: 0x18
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x20
	private readonly ParticleSpawnerLate _particleSpawnerLate; //Field offset: 0x28

	public CharacterWeaponSmokeVfxUpdater(CharacterClientModel characterClientModel, SelectedWeaponModel selectedWeaponModel, ParticleSpawnerLate particleSpawnerLate) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

