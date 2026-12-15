namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class CharacterWeaponDropShellVfxUpdater : LODUpdater
{
	private readonly long _publicId; //Field offset: 0x18
	private readonly CharacterClientModel _characterClientModel; //Field offset: 0x20
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x28
	private readonly BattleCharacterModel _characterModel; //Field offset: 0x30
	private readonly PublicIdModel _globalPublicIdModel; //Field offset: 0x38
	private readonly ParticleSpawnerLate _particleSpawnerLate; //Field offset: 0x40
	private readonly Queue<Single> _vfxSpawnTimes; //Field offset: 0x48
	private float _lastVfxSpawnTime; //Field offset: 0x50

	public CharacterWeaponDropShellVfxUpdater(long publicId, CharacterClientModel characterClientModel, SelectedWeaponModel selectedWeaponModel, BattleCharacterModel characterModel, PublicIdModel globalGlobalPublicIdModel, ParticleSpawnerLate particleSpawnerLate) { }

	private void EmitDelayedVfx() { }

	private void EnqueueParticles() { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private bool IsFirstPersonOpticsActive() { }

}

