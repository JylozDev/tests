namespace Game.Battle.Markers;

public class ProgressMarkerModel : IMarkerModel
{
	[CompilerGenerated]
	private readonly Marker <Marker>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x20
	private readonly Func<Single> _progress; //Field offset: 0x28

	public override bool ForceRemove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool Loop
	{
		 get { } //Length: 3
	}

	public override Marker Marker
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public override Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public float Progress
	{
		 get { } //Length: 37
	}

	public ProgressMarkerModel(Marker marker, Vector3 position, Func<Single> progress) { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	public override bool get_Loop() { }

	[CompilerGenerated]
	public override Marker get_Marker() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	public float get_Progress() { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

}

