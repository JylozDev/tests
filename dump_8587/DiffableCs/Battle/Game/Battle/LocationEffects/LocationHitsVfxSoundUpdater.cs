namespace Game.Battle.LocationEffects;

public class LocationHitsVfxSoundUpdater : IUpdater
{
	private readonly LocationHitsModel _hitsModel; //Field offset: 0x10
	private readonly ParticleRecyclerModel _particleRecyclerModel; //Field offset: 0x18
	private readonly PlayerHitClusterModel _playerHitClusterModel; //Field offset: 0x20
	private readonly ParticleSpawner _particleSpawner; //Field offset: 0x28
	private readonly SoundEmitter _soundEmitter; //Field offset: 0x30
	private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions; //Field offset: 0x38
	private readonly Camera _camera; //Field offset: 0x40
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x48
	private readonly ParticleRecyclerUpdater _recyclerUpdater; //Field offset: 0x50
	private readonly BattleCharacterViewDescription _battleCharacterViewDescription; //Field offset: 0x58
	private WeaponDescription _weapon; //Field offset: 0x60
	private WeaponDescription _eventWeapon; //Field offset: 0x68
	private WeaponDescription _weaponHitGlassSurface; //Field offset: 0x70
	private PhysicsBodyId _bodyId; //Field offset: 0x78

	public LocationHitsVfxSoundUpdater(LocationHitsModel hitsModel, BattleScreenContent battleScreenContent, SoundEmitter soundEmitter, Camera camera, BattleCameraModel cameraModel, LocationDescription locationDescription) { }

	private bool CheckPointWithinCameraFrustum(Vector3 point) { }

	private void Hit2dSound(in LocationHit hit, bool isPlayerOwner) { }

	private void Hit3dSound(in LocationHit hit) { }

	private bool ShouldDrawByHitContext(LocationHit hit) { }

	private bool ShouldDrawHit(in LocationHit hit) { }

	public override void Update() { }

	private void Vfx(in LocationHit hit) { }

}

