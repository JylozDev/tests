namespace Game.Global.SkinCenter.Scene;

public class SkinCenterSceneCameraModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private Nullable<SkinCenterCameraType> _wasCameraType; //Field offset: 0x20

	public SkinCenterSceneCameraModelUpdater(SkinCenterDialogModel dialogModel) { }

	private SkinCenterCameraType GetBattlePassPreviewCameraType() { }

	private SkinCenterCameraType GetCameraType(SkinCenterTab tab) { }

	private SkinCenterCameraType GetNavigationCameraTab(SkinCenterNavigationTabs navigationTab) { }

	private SkinCenterCameraType GetPackPreviewCameraType() { }

	private static SkinCenterCameraType ToBattlePassPreviewCameraType(SkinCenterCameraType cameraType) { }

	private static SkinCenterCameraType ToPackPreviewCameraType(SkinCenterCameraType cameraType) { }

	public override void Update() { }

}

