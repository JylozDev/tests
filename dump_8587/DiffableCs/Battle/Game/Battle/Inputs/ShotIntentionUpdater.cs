namespace Game.Battle.Inputs;

public class ShotIntentionUpdater : IStoppedUpdater
{
	private readonly IBattleEntitiesModel _battleEntities; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18
	private readonly InputModel _shotInput; //Field offset: 0x20
	private readonly ShotIntentionModel _shotIntentionModel; //Field offset: 0x28
	private readonly ShotInputLockModel _shotInputLockModel; //Field offset: 0x30
	private readonly InputIntentionModel _sprintIntentionModel; //Field offset: 0x38
	private bool _isShotInputTriggered; //Field offset: 0x40
	private bool _isShooting; //Field offset: 0x41
	private bool _isManualShotBlocked; //Field offset: 0x42
	private WeaponDescription _weaponDescription; //Field offset: 0x48

	public ShotIntentionUpdater(BattleModel battle) { }

	private bool CanShoot(WeaponDescription weapon, BattleCharacterModel serverModel) { }

	private void ContinueFire(WeaponDescription weapon, BattleCharacterModel serverModel) { }

	private void StartFire(WeaponDescription weapon) { }

	public override void Stop() { }

	private void StopFire() { }

	public override void Update() { }

	private void UpdateShotLockModel(bool isShotInputTriggered, WeaponDescription weapon) { }

}

