namespace Game.Battle.Markers;

public class MovementMarkerModel : IMarkerModel
{
	[CompilerGenerated]
	private readonly Marker <Marker>k__BackingField; //Field offset: 0x10
	private readonly SetMovementModel _movementModel; //Field offset: 0x18
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x20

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
		 get { } //Length: 49
	}

	public MovementMarkerModel(Marker marker, SetMovementModel movementModel) { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	public override bool get_Loop() { }

	[CompilerGenerated]
	public override Marker get_Marker() { }

	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

}

