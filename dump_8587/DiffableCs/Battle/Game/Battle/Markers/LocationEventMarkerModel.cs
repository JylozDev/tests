namespace Game.Battle.Markers;

public class LocationEventMarkerModel : IMarkerModel
{
	[CompilerGenerated]
	private readonly Marker <Marker>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <StartTimer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <EndTimer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsPreparing>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <IsCargoAtPosition>k__BackingField; //Field offset: 0x39

	public long EndTimer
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

	public bool IsCargoAtPosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPreparing
	{
		[CompilerGenerated]
		 get { } //Length: 5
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
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public long StartTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationEventMarkerModel(Marker marker, Vector3 position, bool isCargoAtPosition, bool isPreparing, long endTimer, long startTimer) { }

	[CompilerGenerated]
	public long get_EndTimer() { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	[CompilerGenerated]
	public bool get_IsCargoAtPosition() { }

	[CompilerGenerated]
	public bool get_IsPreparing() { }

	public override bool get_Loop() { }

	[CompilerGenerated]
	public override Marker get_Marker() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public long get_StartTimer() { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

}

