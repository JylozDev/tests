namespace Game.Battle.Ui.HUD.Compass;

public class CompassArrowsUpdater : IUpdater
{
	private readonly CompassMarkersModel _markersModel; //Field offset: 0x10
	private readonly CompassView _view; //Field offset: 0x18

	public CompassArrowsUpdater(CompassMarkersModel markersModel, CompassView view) { }

	public override void Update() { }

}

