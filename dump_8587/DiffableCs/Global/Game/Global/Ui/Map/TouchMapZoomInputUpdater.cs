namespace Game.Global.UI.Map;

public class TouchMapZoomInputUpdater : IUpdater
{
	private readonly MapModel _mapModel; //Field offset: 0x10
	private readonly MapViewDescription _mapViewDescription; //Field offset: 0x18
	private readonly InputAction _zoomOut; //Field offset: 0x20
	private readonly InputAction _zoomIn; //Field offset: 0x28

	public TouchMapZoomInputUpdater(BattleActions inputActions, MapModel mapModel, MapViewDescription mapViewDescription) { }

	public override void Update() { }

}

