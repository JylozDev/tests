namespace Game.Battle.Markers;

public class DefaultMarkerModel : IMarkerModel
{
	[CompilerGenerated]
	private readonly Marker <Marker>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <Loop>k__BackingField; //Field offset: 0x21

	public override bool ForceRemove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool Loop
	{
		[CompilerGenerated]
		 get { } //Length: 5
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
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public DefaultMarkerModel(Marker marker, Vector3 position, bool loop = false) { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	[CompilerGenerated]
	public override bool get_Loop() { }

	[CompilerGenerated]
	public override Marker get_Marker() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

}

