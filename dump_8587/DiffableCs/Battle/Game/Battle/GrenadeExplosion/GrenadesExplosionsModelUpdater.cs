namespace Game.Battle.GrenadeExplosion;

public class GrenadesExplosionsModelUpdater : UpdaterPoolItem, IUpdater
{
	private static readonly HashSet<PhysicsBodyId> _battleCharactersBroadPhaseResult; //Field offset: 0x0
	private static readonly HashSet<PhysicsBodyId> _nonBattleCharactersBroadPhaseResult; //Field offset: 0x8
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x28
	private GrenadesExplosionsModel _grenadesExplosionsModel; //Field offset: 0x30
	private ClientGrenadeTriggerModel _grenadeTriggerModel; //Field offset: 0x38
	private SetMovementModel _movementModel; //Field offset: 0x40
	private GrenadeDescription _description; //Field offset: 0x48
	private HitBoxesModel _hitBoxesModel; //Field offset: 0x50
	private RaycastModel _raycastModel; //Field offset: 0x58
	private INow _now; //Field offset: 0x60

	private static GrenadesExplosionsModelUpdater() { }

	public GrenadesExplosionsModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadesExplosionsModelUpdater Init(BattleModel battleModel, GrenadeEntityModel grenadeEntityModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, INow now) { }

	protected virtual void OnUpdate() { }

}

