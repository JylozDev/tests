namespace Game.Global.Reputation;

public class ReputationResetRotationModelUpdater : IUpdater
{
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x10
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x18
	private ReputationCameraType _wasCameraType; //Field offset: 0x20
	private bool _needUseResetRotation; //Field offset: 0x24
	private float _wasResetRotation; //Field offset: 0x28

	public ReputationResetRotationModelUpdater(ReputationDialogModel dialogModel, CustomizeSceneRotationModel rotationModel) { }

	public override void Update() { }

}

