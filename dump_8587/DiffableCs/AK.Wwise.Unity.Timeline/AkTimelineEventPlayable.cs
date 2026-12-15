//Type is in global namespace

public class AkTimelineEventPlayable : PlayableAsset, ITimelineClipAsset
{
	public Event akEvent; //Field offset: 0x18
	[SerializeField]
	private AkCurveInterpolation blendInCurve; //Field offset: 0x20
	[SerializeField]
	private AkCurveInterpolation blendOutCurve; //Field offset: 0x24
	public float eventDurationMax; //Field offset: 0x28
	public float eventDurationMin; //Field offset: 0x2C
	public TimelineClip owningClip; //Field offset: 0x30
	[SerializeField]
	private bool retriggerEvent; //Field offset: 0x38
	public bool UseWwiseEventDuration; //Field offset: 0x39
	public bool PrintDebugInformation; //Field offset: 0x3A
	[SerializeField]
	private bool StopEventAtClipEnd; //Field offset: 0x3B

	private override ClipCaps UnityEngine.Timeline.ITimelineClipAsset.clipCaps
	{
		private get { } //Length: 6
	}

	public AkTimelineEventPlayable() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	private override ClipCaps UnityEngine.Timeline.ITimelineClipAsset.get_clipCaps() { }

}

