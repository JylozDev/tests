namespace Game.Global.UI.Map;

public class MapZoomInputUpdater : IUpdater
{
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x10
	private readonly MapModel _mapModel; //Field offset: 0x18
	private readonly MapViewDescription _mapViewDescription; //Field offset: 0x20
	private readonly InputAction _zoomOut; //Field offset: 0x28
	private readonly InputAction _zoomIn; //Field offset: 0x30
	private readonly InputAction _pointerPosition; //Field offset: 0x38
	private readonly IUpdater _zoomInUpdater; //Field offset: 0x40
	private readonly IUpdater _zoomOutUpdater; //Field offset: 0x48

	public MapZoomInputUpdater(BattleActions inputActions, GlobalUISoundModel uiSoundModel, MapModel mapModel, ClickButtonView zoomIn, ClickButtonView zoomOut, MapViewDescription mapViewDescription) { }

	private void OnZoom(bool zoomIn) { }

	private void OnZoomIn() { }

	private void OnZoomOut() { }

	public override void Update() { }

	private void UpdateZoomInputActions() { }

}

