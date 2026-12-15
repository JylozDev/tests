namespace Game.Battle.Map;

public class TimerAlphaMapMarkerModel : IMapMarkerModel
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly MapMarkerType <MarkerType>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly long <FadeDelay>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <Duration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <MinimapDuration>k__BackingField; //Field offset: 0x30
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

	public override MapMarkerType MarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public private long MinimapDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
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

	public TimerAlphaMapMarkerModel(MapMarkerType markerType, long fadeDelay, Vector3 position, long duration, long minimapDuration, long startTs) { }

	[CompilerGenerated]
	public long get_Duration() { }

	[CompilerGenerated]
	public long get_FadeDelay() { }

	[CompilerGenerated]
	public override MapMarkerType get_MarkerType() { }

	[CompilerGenerated]
	public long get_MinimapDuration() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public long get_StartTs() { }

	[CompilerGenerated]
	private void set_Duration(long value) { }

	[CompilerGenerated]
	private void set_MinimapDuration(long value) { }

	[CompilerGenerated]
	private void set_StartTs(long value) { }

	public void UpdateData(long duration, long minimapDuration, long startTs) { }

}

