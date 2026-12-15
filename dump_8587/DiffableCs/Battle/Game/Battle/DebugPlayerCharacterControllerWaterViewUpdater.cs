namespace Game.Battle;

public class DebugPlayerCharacterControllerWaterViewUpdater : IUpdater
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18

	public DebugPlayerCharacterControllerWaterViewUpdater(PhysicsSceneModel physicsSceneModel, BattleCharacterModel serverModel) { }

	public override void Update() { }

}

