namespace Game.Global.CustomizeScene;

public class CustomizeSceneResetSceneRotationModelUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterDialogModel; //Field offset: 0x10
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x18
	private readonly CustomizeSceneRotationView<SkinCenterCameraType> _rotateView; //Field offset: 0x20

	public CustomizeSceneResetSceneRotationModelUpdater(CustomizeSceneRotationModel rotationModel, CustomizeSceneRotationView<SkinCenterCameraType> rotateView, SkinCenterSceneModel skinCenterDialogModel) { }

	public override void Update() { }

}

