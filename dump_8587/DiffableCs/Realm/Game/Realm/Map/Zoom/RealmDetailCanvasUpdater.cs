namespace Game.Realm.Map.Zoom;

public class RealmDetailCanvasUpdater : IUpdater
{
	private readonly RealmMapCanvas _canvasView; //Field offset: 0x10
	private readonly RealmDetailModel _detailModel; //Field offset: 0x18
	private Nullable<Boolean> _needShow; //Field offset: 0x20
	private Nullable<Boolean> _isActive; //Field offset: 0x22

	public RealmDetailCanvasUpdater(RealmMapCanvas canvasView, RealmDetailModel detailModel) { }

	private void Show(bool value) { }

	public override void Update() { }

}

