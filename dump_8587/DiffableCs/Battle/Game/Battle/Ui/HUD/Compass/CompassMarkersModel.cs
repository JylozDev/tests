namespace Game.Battle.Ui.HUD.Compass;

public class CompassMarkersModel
{
	private readonly HashSet<CompassMarkerModel> _markers; //Field offset: 0x10
	private readonly HashSet<CompassMarkerModel> _addedMarkers; //Field offset: 0x18
	private readonly HashSet<CompassMarkerModel> _removedMarkers; //Field offset: 0x20

	public HashSet<CompassMarkerModel> AddedMarkers
	{
		 get { } //Length: 5
	}

	public HashSet<CompassMarkerModel> Markers
	{
		 get { } //Length: 5
	}

	public HashSet<CompassMarkerModel> RemovedMarkers
	{
		 get { } //Length: 5
	}

	public CompassMarkersModel() { }

	public void AddMarker(CompassMarkerModel marker) { }

	public void ClearMarkers() { }

	public HashSet<CompassMarkerModel> get_AddedMarkers() { }

	public HashSet<CompassMarkerModel> get_Markers() { }

	public HashSet<CompassMarkerModel> get_RemovedMarkers() { }

	public void RemoveMarker(CompassMarkerModel marker) { }

}

