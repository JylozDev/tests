namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeGasAffectsCharacterModelUpdater : UpdaterPoolItem, IUpdater
{
	private static readonly HashSet<PhysicsBodyId> _battleCharactersBroadPhaseResult; //Field offset: 0x0
	private static readonly HashSet<PhysicsBodyId> _nonBattleCharactersBroadPhaseResult; //Field offset: 0x8
	private GrenadeTriggerModel _grenadeTrigger; //Field offset: 0x20
	private ClientGrenadeTriggerModel _clientTriggerModel; //Field offset: 0x28
	private SetMovementModel _grenadePosition; //Field offset: 0x30
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private GrenadeDescription _description; //Field offset: 0x40
	private long _effectDuration; //Field offset: 0x48
	private INow _now; //Field offset: 0x50
	private PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x58

	private static GrenadeGasAffectsCharacterModelUpdater() { }

	public GrenadeGasAffectsCharacterModelUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public GrenadeGasAffectsCharacterModelUpdater Init(BattleModel battleModel, GrenadeEntityModel grenadeEntity, INow now) { }

	protected virtual void OnUpdate() { }

}

