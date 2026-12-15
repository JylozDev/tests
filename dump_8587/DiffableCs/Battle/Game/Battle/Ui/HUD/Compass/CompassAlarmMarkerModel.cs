namespace Game.Battle.Ui.HUD.Compass;

public sealed class CompassAlarmMarkerModel : CompassMarkerModel
{
	[CompilerGenerated]
	private readonly long <FadeDelay>k__BackingField; //Field offset: 0x28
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

	public private long StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public CompassAlarmMarkerModel(Vector3 worldPosition, long fadeDelay, long duration, long startTs) { }

	[CompilerGenerated]
	public long get_Duration() { }

	[CompilerGenerated]
	public long get_FadeDelay() { }

	[CompilerGenerated]
	public long get_StartTs() { }

	[CompilerGenerated]
	private void set_Duration(long value) { }

	[CompilerGenerated]
	private void set_StartTs(long value) { }

	public void UpdateData(long duration, long startTs) { }

}

