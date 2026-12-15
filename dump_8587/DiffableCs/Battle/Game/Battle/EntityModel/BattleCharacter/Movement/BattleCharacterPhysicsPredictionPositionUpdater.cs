namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class BattleCharacterPhysicsPredictionPositionUpdater : IUpdater
{
	private const float _correctionSpeed = 0,3; //Field offset: 0x0
	private readonly PredictionSimulationModel _predictionSimulationModel; //Field offset: 0x10
	private readonly BattleCharacterModel _simulatedModel; //Field offset: 0x18
	private readonly SetMovementModel _setMovement; //Field offset: 0x20
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x28
	private Vector3 _physicsPredictionOffset; //Field offset: 0x30

	public BattleCharacterPhysicsPredictionPositionUpdater(PredictionSimulationModel predictionSimulationModel, BattleCharacterModel simulatedModel, SetMovementModel setMovement, PhysicsSceneModel physicsSceneModel) { }

	public override void Update() { }

}

