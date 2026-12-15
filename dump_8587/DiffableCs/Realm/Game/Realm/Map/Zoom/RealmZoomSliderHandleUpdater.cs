namespace Game.Realm.Map.Zoom;

public class RealmZoomSliderHandleUpdater : IUpdater
{
	private readonly MapCameraModel _model; //Field offset: 0x10
	private readonly RectTransform _handleView; //Field offset: 0x18

	public RealmZoomSliderHandleUpdater(MapCameraModel model, RectTransform handleView) { }

	public override void Update() { }

}

