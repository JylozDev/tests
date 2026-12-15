namespace Game.Battle.Map.MapObjectInfoPanelViews;

public class MapZoomOnTapMissUpdater : IUpdater
{
	private readonly InputActions _inputActions; //Field offset: 0x10
	private readonly MapDialogModel _dialogModel; //Field offset: 0x18
	private readonly InBattleSettingsModel _settingsModel; //Field offset: 0x20
	private readonly MapView _mapView; //Field offset: 0x28
	private readonly RectTransform _view; //Field offset: 0x30

	public MapZoomOnTapMissUpdater(InputActions inputActions, MapDialogModel dialogModel, InBattleSettingsModel settingsModel, MapObjectInfoPanelView view, MapView mapView) { }

	public override void Update() { }

}

