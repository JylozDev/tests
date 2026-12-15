namespace Game.Battle.Markers;

public class MarkersModel : IMarkersModel
{
	private int _counter; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<IMarkerModel> <IncomingMarkers>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HashSet<IMarkerModel> <Removed>k__BackingField; //Field offset: 0x20
	public readonly Dictionary<IMarkerModel, MarkerView> ActiveMarkers; //Field offset: 0x28

	public HashSet<IMarkerModel> IncomingMarkers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<IMarkerModel> Removed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MarkersModel() { }

	public override void AddMarker(IMarkerModel model) { }

	public void Clear() { }

	[CompilerGenerated]
	public HashSet<IMarkerModel> get_IncomingMarkers() { }

	[CompilerGenerated]
	public HashSet<IMarkerModel> get_Removed() { }

	public override void RemoveMarker(IMarkerModel model) { }

}

