namespace Game.Battle.Map.MapObjectInfoPanelViews;

public class MapObjectInfoPanelPositionUpdater : IUpdater
{
	private readonly MapDialogView _view; //Field offset: 0x10
	private readonly MapDialogModel _model; //Field offset: 0x18
	private readonly MapSizeModel _mapSizeModel; //Field offset: 0x20
	private readonly RectTransform _infoView; //Field offset: 0x28
	private IMapMarkerModel _markerModel; //Field offset: 0x30
	private HorizontalAnchor _horizontalAnchor; //Field offset: 0x38
	private bool _wasInScreen; //Field offset: 0x3C

	public MapObjectInfoPanelPositionUpdater(MapDialogModel model, MapSizeModel mapSizeModel, MapDialogView view) { }

	public override void Update() { }

}

