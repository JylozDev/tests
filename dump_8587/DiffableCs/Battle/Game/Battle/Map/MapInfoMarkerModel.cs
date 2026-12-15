namespace Game.Battle.Map;

public class MapInfoMarkerModel : IMapMarkerModel
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <MarkerPosition>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly MapMarkerType <MarkerType>k__BackingField; //Field offset: 0x28

	public Vector3 MarkerPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public override MapMarkerType MarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public MapInfoMarkerModel(MapMarkerType markerType, Vector3 position, Vector3 markerPosition) { }

	[CompilerGenerated]
	public Vector3 get_MarkerPosition() { }

	[CompilerGenerated]
	public override MapMarkerType get_MarkerType() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

}

