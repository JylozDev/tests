namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadeTargetsDebugViewUpdater : IUpdater
{
	private readonly SetMovementModel _setMovement; //Field offset: 0x10
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x18
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x20
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x28
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x30
	private readonly RaycastModel _raycastModel; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40
	private readonly GrenadeDescription _grenadeDescription; //Field offset: 0x48
	private readonly bool _enabled; //Field offset: 0x50
	private readonly List<ValueTuple`2<Boolean, Vector3>> _battleCharactersDebugResult; //Field offset: 0x58

	public GrenadeTargetsDebugViewUpdater(SetMovementModel setMovement, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, IBattleEntitiesModel battleEntitiesModel, GrenadeDescription grenadeDescription, bool enabled) { }

	private BattleCharacterModel FromServerToSimulatedBattleCharacter(BattleCharacterModel server) { }

	public override void Update() { }

}

