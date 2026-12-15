namespace Game.Battle.Markers.Markers3D.Models;

public sealed class Marker3DNpcModel : Marker3DModel
{
	[CompilerGenerated]
	private readonly FlagComponent <IsVigilant>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly FlagComponent <IsDead>k__BackingField; //Field offset: 0x28

	public FlagComponent IsDead
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FlagComponent IsVigilant
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Marker3DNpcModel(MapMarkerType markerType, Vector3 position, bool isVigilant) { }

	[CompilerGenerated]
	public FlagComponent get_IsDead() { }

	[CompilerGenerated]
	public FlagComponent get_IsVigilant() { }

}

