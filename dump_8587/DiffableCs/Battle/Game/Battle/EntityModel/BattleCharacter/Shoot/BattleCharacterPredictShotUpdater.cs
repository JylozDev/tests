namespace Game.Battle.EntityModel.BattleCharacter.Shoot;

public class BattleCharacterPredictShotUpdater : IUpdater
{
	private const long _lifetime = 1000; //Field offset: 0x0
	private readonly PhysicsBodyId _bodyId; //Field offset: 0x10
	private readonly int _id; //Field offset: 0x18
	private readonly ShotArgsModel _shotArgsModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly LocationHitsModel _locationHitsModel; //Field offset: 0x38
	private readonly ShotResultModel _shotResultModel; //Field offset: 0x40
	private readonly CharactersShotsModel _charactersShotsModel; //Field offset: 0x48
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x50
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x58
	private readonly IWeaponModel _weaponModel; //Field offset: 0x60
	private readonly RaycastModel _raycastModel; //Field offset: 0x68
	private readonly FireModel _fireModel; //Field offset: 0x70
	private long _lastShotTickIndex; //Field offset: 0x78
	private bool _wasFiring; //Field offset: 0x80

	public BattleCharacterPredictShotUpdater(BattleCharacterModel simulatedModel, TimeModel time, IBattleEntitiesModel battleEntitiesModel, LocationHitsModel locationHitsModel, CharactersShotsModel charactersShotsModel, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel) { }

	public override void Update() { }

}

