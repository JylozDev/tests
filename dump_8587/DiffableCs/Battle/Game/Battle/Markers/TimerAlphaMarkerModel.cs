namespace Game.Battle.Markers;

public class TimerAlphaMarkerModel : IMarkerModel
{
	[CompilerGenerated]
	private readonly Marker <Marker>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <FadeDelay>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private long <Duration>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private long <StartTs>k__BackingField; //Field offset: 0x38

	public private long Duration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public long FadeDelay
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

	public private long StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public TimerAlphaMarkerModel(Marker marker, long fadeDelay, Vector3 position, long duration, long startTs) { }

	[CompilerGenerated]
	public long get_Duration() { }

	[CompilerGenerated]
	public long get_FadeDelay() { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	public override bool get_Loop() { }

	[CompilerGenerated]
	public override Marker get_Marker() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public long get_StartTs() { }

	[CompilerGenerated]
	private void set_Duration(long value) { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

	[CompilerGenerated]
	private void set_StartTs(long value) { }

	public void UpdateData(long duration, long startTs) { }

}

