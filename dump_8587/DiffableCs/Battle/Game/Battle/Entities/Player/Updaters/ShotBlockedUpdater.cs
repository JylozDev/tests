namespace Game.Battle.Entities.Player.Updaters;

public class ShotBlockedUpdater : IUpdater
{
	private const float _eps = 0,001; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x18
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x20
	private readonly ShotBlockedModel _shotBlockedModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x38
	private readonly RaycastModel _raycastModel; //Field offset: 0x40
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private readonly RaycastResult _raycastResult; //Field offset: 0x58

	public ShotBlockedUpdater(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, RaycastModel raycastModel, SphereCastModel sphereCastModel, INow now) { }

	private static Vector3 CalculateShotPosition(Vector3 transformPosition, Quaternion rotation, CharacterCrouchModel crouchModel, IPrimitiveModel<AimModeDescription> aimModeModel, WeaponDescription weapon) { }

	private HitBoxesData GetHitBoxesData() { }

	private bool IsBlockingContact(PhysicsBodyId bodyId) { }

	public override void Update() { }

}

