namespace Game.Global.CustomizeScene;

public class ReputationResetSceneRotationModelUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterDialogModel; //Field offset: 0x10
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x18
	private readonly CustomizeSceneRotationView<ReputationCameraType> _rotateView; //Field offset: 0x20
	private readonly ReputationSceneModel _reputationSceneModel; //Field offset: 0x28

	public ReputationResetSceneRotationModelUpdater(CustomizeSceneRotationModel rotationModel, CustomizeSceneRotationView<ReputationCameraType> rotateView, ReputationSceneModel reputationSceneModel) { }

	private float GetRotation() { }

	public override void Update() { }

}

