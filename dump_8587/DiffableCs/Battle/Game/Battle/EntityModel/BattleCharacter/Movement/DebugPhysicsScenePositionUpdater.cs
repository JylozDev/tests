namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class DebugPhysicsScenePositionUpdater : IUpdater
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly PhysicsBodyId _bodyId; //Field offset: 0x18
	private readonly CharacterControllerModel _characterControllerModel; //Field offset: 0x20

	public DebugPhysicsScenePositionUpdater(PhysicsSceneModel physicsSceneModel, PhysicsBodyId bodyId, CharacterControllerModel characterControllerModel) { }

	public override void Update() { }

}

