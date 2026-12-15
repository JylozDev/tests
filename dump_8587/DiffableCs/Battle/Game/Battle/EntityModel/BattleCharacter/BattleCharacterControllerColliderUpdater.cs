namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterControllerColliderUpdater : IUpdater
{
	private readonly int _playerEntityId; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private long _previousTickIndex; //Field offset: 0x30

	public BattleCharacterControllerColliderUpdater(int playerEntityId, IBattleEntitiesModel battleEntitiesModel, PhysicsSceneModel physicsSceneModel, TimeModel time) { }

	public override void Update() { }

}

