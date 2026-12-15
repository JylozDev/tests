namespace Game.Battle.Map;

public class MapMarkersModel
{
	private readonly List<IMapMarkerModel> _newMarkers; //Field offset: 0x10
	private readonly List<IMapMarkerModel> _removeMarkers; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HashSet<IMapMarkerModel> <Markers>k__BackingField; //Field offset: 0x20
	public readonly Dictionary<IMapMarkerModel, MapMarkerViewData> StaticMarkerViews; //Field offset: 0x28
	public readonly Dictionary<IMapMarkerModel, MapMarkerViewData> DynamicMarkerViews; //Field offset: 0x30

	public HashSet<IMapMarkerModel> Markers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<IMapMarkerModel> NewMarkers
	{
		 get { } //Length: 5
	}

	public List<IMapMarkerModel> RemoveMarkers
	{
		 get { } //Length: 5
	}

	public MapMarkersModel() { }

	public void AddMarker(IMapMarkerModel model) { }

	[CompilerGenerated]
	public HashSet<IMapMarkerModel> get_Markers() { }

	public List<IMapMarkerModel> get_NewMarkers() { }

	public List<IMapMarkerModel> get_RemoveMarkers() { }

	public void RemoveMarker(IMapMarkerModel model) { }

}

