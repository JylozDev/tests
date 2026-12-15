namespace Game.Battle.Entities.BattleCharacter.Shoot;

public class BattleCharacterBulletTrailVfxUpdater : IUpdater
{
	private readonly ShotResultModel _shotResult; //Field offset: 0x10
	private readonly SelectedWeaponModel _selectedWeaponModel; //Field offset: 0x18
	private readonly BattleCharacterClientModel _clientModel; //Field offset: 0x20
	private readonly BulletTrailVfxSpawner _vfxSpawner; //Field offset: 0x28
	private readonly ShotArgsModel _shotArgs; //Field offset: 0x30
	private long _tickIndex; //Field offset: 0x38

	public BattleCharacterBulletTrailVfxUpdater(BattleCharacterModel battleCharacterModel, SelectedWeaponModel selectedWeaponModel, BattleScreenView screenView, BattleCharacterClientModel clientModel) { }

	private Vector3 GetEndPosition(int index) { }

	private WeaponShotPatternDescription GetPattern(WeaponDescription weapon) { }

	private Vector3 GetStartPosition() { }

	public override void Update() { }

}

