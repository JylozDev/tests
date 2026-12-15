namespace Game.Global.UI.Camera;

public class UiCameraRenderTypeViewUpdater : IUpdater
{
	private readonly UiCameraCanvasView _view; //Field offset: 0x10
	private readonly Camera[] _baseCameras; //Field offset: 0x18
	private CameraRenderType _renderType; //Field offset: 0x20

	public UiCameraRenderTypeViewUpdater(InBattleSettingsModel inBattleSettingsModel, UiCameraCanvasView view, List<IScreenModel> nonBlurrableScreens, Camera[] baseCameras) { }

	private CameraRenderType GetCameraRenderType() { }

	public override void Update() { }

}

