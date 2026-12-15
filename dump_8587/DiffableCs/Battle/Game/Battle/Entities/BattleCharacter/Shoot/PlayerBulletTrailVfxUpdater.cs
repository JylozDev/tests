namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class PlayerBulletTrailVfxUpdater : IUpdater
{
	private readonly ShotResultModel _shotResultModel; //Field offset: 0x10
	private readonly CharacterClientModel _characterClientModel; //Field offset: 0x18
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x20
	private readonly BulletTrailVfxSpawner _bulletTrailVfxSpawner; //Field offset: 0x28
	private readonly AimingModel _aimingModel; //Field offset: 0x30
	private readonly ShotArgsModel _shotArgs; //Field offset: 0x38
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x40
	private long _targetTickIndex; //Field offset: 0x48
	private readonly Transform _intermediateMuzzlePositionView; //Field offset: 0x50

	public PlayerBulletTrailVfxUpdater(BattleCharacterModel battleCharacterModel, CharacterClientModel characterClientModel, SelectedWeaponModel selectedWeaponModel, Transform intermediatePosition, BattleScreenView battleScreenView) { }

	private Vector3 GetEndPosition(int index) { }

	private Vector3 GetStartPosition() { }

	public override void Update() { }

}

