namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterControllerRigidBodyEnabledUpdater : IUpdater
{
	private readonly int _playerEntityId; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x28
	private long _previousTickIndex; //Field offset: 0x30

	public BattleCharacterControllerRigidBodyEnabledUpdater(int playerEntityId, IBattleEntitiesModel battleEntitiesModel, TimeModel time, PhysicsSceneModel physicsSceneModel) { }

	public override void Update() { }

}

