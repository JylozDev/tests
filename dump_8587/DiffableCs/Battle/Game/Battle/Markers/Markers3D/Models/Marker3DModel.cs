namespace Game.Battle.Markers.Markers3D.Models;

public abstract class Marker3DModel
{
	[CompilerGenerated]
	private readonly MarkerTypeComponent <MarkerType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PositionComponent <Position>k__BackingField; //Field offset: 0x18

	public MarkerTypeComponent MarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PositionComponent Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected Marker3DModel(MapMarkerType markerType, Vector3 position) { }

	[CompilerGenerated]
	public MarkerTypeComponent get_MarkerType() { }

	[CompilerGenerated]
	public PositionComponent get_Position() { }

}

