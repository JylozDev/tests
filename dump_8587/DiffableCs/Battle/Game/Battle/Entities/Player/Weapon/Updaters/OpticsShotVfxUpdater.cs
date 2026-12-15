namespace Game.Battle.Entities.Player.Weapon.Updaters;

public class OpticsShotVfxUpdater : IUpdater
{
	private readonly ShotResultModel _shotResultModel; //Field offset: 0x10
	private readonly BulletTrailVfxSpawner _spawner; //Field offset: 0x18
	private readonly Transform _muzzle; //Field offset: 0x20
	private readonly WeaponViewDescription _weaponViewDescription; //Field offset: 0x28
	private readonly ScopesLoadingModel _loadingModel; //Field offset: 0x30
	private readonly CharacterFireModel _fireModel; //Field offset: 0x38
	private readonly IPrimitiveModel<AimModeDescription> _aimModeModel; //Field offset: 0x40
	private readonly Dictionary<AimModeDescription, WeaponAimViewDescription> _weaponAimViewDescriptions; //Field offset: 0x48
	private readonly AimingModel _aiming; //Field offset: 0x50
	private ParticleSystem _vfx; //Field offset: 0x58
	private IDisposableContent<ParticleSystem> _vfxContent; //Field offset: 0x60
	private bool _isContentLoaded; //Field offset: 0x68
	private long _targetTickIndex; //Field offset: 0x70

	public OpticsShotVfxUpdater(BattleScreenView battleScreenView, CharacterFireModel fireModel, IPrimitiveModel<AimModeDescription> aimModeModel, Dictionary<AimModeDescription, WeaponAimViewDescription> weaponAimViewDescriptions, AimingModel aiming, ShotResultModel shotResultModel, Transform muzzle, WeaponViewDescriptions weaponViewDescriptions, WeaponViewDescription weaponViewDescription, ScopesLoadingModel loadingModel, IRegisterDisposable disposable) { }

	private void Dispose() { }

	private Vector3 GetEndPosition(int index) { }

	private Vector3 GetStartPosition() { }

	public override void Update() { }

}

