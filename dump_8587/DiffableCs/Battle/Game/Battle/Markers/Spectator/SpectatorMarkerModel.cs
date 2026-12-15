namespace Game.Battle.Markers.Spectator;

public class SpectatorMarkerModel : IMarkerModel
{
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly bool <Loop>k__BackingField; //Field offset: 0x1D
	[CompilerGenerated]
	private SpectatorState <State>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private float <Progress>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private bool <IsProgressFinished>k__BackingField; //Field offset: 0x28

	public override bool ForceRemove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsProgressFinished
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
		 get { } //Length: 6
	}

	public override Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public float Progress
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public SpectatorState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SpectatorMarkerModel(Vector3 position, SpectatorState state) { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	[CompilerGenerated]
	public bool get_IsProgressFinished() { }

	[CompilerGenerated]
	public override bool get_Loop() { }

	public override Marker get_Marker() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public float get_Progress() { }

	[CompilerGenerated]
	public SpectatorState get_State() { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

	[CompilerGenerated]
	public void set_IsProgressFinished(bool value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	public void set_Progress(float value) { }

	[CompilerGenerated]
	public void set_State(SpectatorState value) { }

}

