namespace Game.Battle.Map;

public class StaticMapMarkerModel : IMapMarkerModel
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MapMarkerType <MarkerType>k__BackingField; //Field offset: 0x1C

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

	public StaticMapMarkerModel(Vector3 position, MapMarkerType markerType) { }

	[CompilerGenerated]
	public override MapMarkerType get_MarkerType() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

}

