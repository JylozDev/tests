namespace Game.Global.Reputation;

public class ReputationRotationSceneModelUpdater : IUpdater
{
	private readonly CharacterRotationModel _characterRotationModel; //Field offset: 0x10
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x18
	private readonly ReputationSceneView _sceneView; //Field offset: 0x20

	public ReputationRotationSceneModelUpdater(ReputationDialogModel dialogModel, ReputationSceneView view) { }

	public override void Update() { }

}

