namespace Game.Battle.Markers;

public class TimerMarkerModel : IMarkerModel
{
	[CompilerGenerated]
	private readonly long <EndTs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Marker <Marker>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <Loop>k__BackingField; //Field offset: 0x29

	public long EndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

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
		 get { } //Length: 4
	}

	public override Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public TimerMarkerModel(Marker marker, Vector3 position, long endTs) { }

	[CompilerGenerated]
	public long get_EndTs() { }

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

}

