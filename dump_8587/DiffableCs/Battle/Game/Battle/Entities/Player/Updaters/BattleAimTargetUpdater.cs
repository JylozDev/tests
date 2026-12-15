namespace Game.Battle.Entities.Player.Updaters;

public class BattleAimTargetUpdater : IUpdater
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x18
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x20
	private readonly AimTargetModel _aimTargetModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x38
	private readonly RaycastModel _raycastModel; //Field offset: 0x40
	private readonly CinemachineBrain _cinemachineBrain; //Field offset: 0x48
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x50
	private readonly float _maxRaycastDistance; //Field offset: 0x58

	public BattleAimTargetUpdater(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, CinemachineBrain cinemachineBrain, RaycastModel raycastModel, WeaponViewDescriptions weaponViewDescriptions) { }

	private void RaycastTarget() { }

	public override void Update() { }

}

