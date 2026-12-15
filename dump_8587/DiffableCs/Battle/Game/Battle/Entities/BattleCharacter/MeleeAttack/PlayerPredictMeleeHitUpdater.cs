namespace Game.Battle.Entities.BattleCharacter.MeleeAttack;

public class PlayerPredictMeleeHitUpdater : IUpdater
{
	private const bool _debugEnabled = False; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x18
	private readonly RaycastModel _raycastModel; //Field offset: 0x20
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0x28
	private readonly MeleeAttackModel _meleeAttack; //Field offset: 0x30
	private readonly ClientImmunePopupModel _immuneModel; //Field offset: 0x38
	private readonly PredictHitsModel _predictHits; //Field offset: 0x40
	private readonly IMovementModel _movement; //Field offset: 0x48
	private readonly CharacterRotationModel _rotation; //Field offset: 0x50
	private readonly TimeModel _time; //Field offset: 0x58
	private readonly INow _now; //Field offset: 0x60
	private readonly CharacterCrouchModel _crouch; //Field offset: 0x68
	private readonly PhysicsBodyId _bodyId; //Field offset: 0x70
	private readonly PhysicsBodiesModel _bodies; //Field offset: 0x78
	private long _lastTs; //Field offset: 0x80

	public PlayerPredictMeleeHitUpdater(BattleModel battleModel, PlayerClientModel client, BattleCharacterModel server, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, SphereCastModel sphereCastModel, TimeModel time) { }

	private void DrawDebugMeleeAttack(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 target, RaycastResult raycastResult) { }

	public override void Update() { }

}

