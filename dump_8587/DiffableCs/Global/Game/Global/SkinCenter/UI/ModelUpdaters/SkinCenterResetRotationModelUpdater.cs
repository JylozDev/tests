namespace Game.Global.SkinCenter.UI.ModelUpdaters;

public class SkinCenterResetRotationModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterDialogModel; //Field offset: 0x18
	private readonly CustomizeSceneRotationModel _rotationModel; //Field offset: 0x20
	private SkinCenterCameraType _wasCameraType; //Field offset: 0x28
	private bool _wasNavigation; //Field offset: 0x2C

	public SkinCenterResetRotationModelUpdater(SkinCenterDialogModel dialogModel, CustomizeSceneRotationModel rotationModel) { }

	public override void Update() { }

}

