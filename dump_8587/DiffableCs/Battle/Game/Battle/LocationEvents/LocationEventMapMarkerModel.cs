namespace Game.Battle.LocationEvents;

public class LocationEventMapMarkerModel : IMapMarkerModel
{
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MapMarkerType <MarkerType>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly long <StartTimer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <EndTimer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsPreparing>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <IsCargoAtPosition>k__BackingField; //Field offset: 0x31

	public long EndTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public override MapMarkerType MarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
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

	public LocationEventMapMarkerModel(Vector3 position, MapMarkerType markerType, bool isCargoAtPosition, bool isPreparing, long endTimer, long startTimer) { }

	[CompilerGenerated]
	public long get_EndTimer() { }

	[CompilerGenerated]
	public bool get_IsCargoAtPosition() { }

	[CompilerGenerated]
	public bool get_IsPreparing() { }

	[CompilerGenerated]
	public override MapMarkerType get_MarkerType() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public long get_StartTimer() { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

}

