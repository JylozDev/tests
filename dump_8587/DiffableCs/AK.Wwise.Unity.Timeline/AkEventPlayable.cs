//Type is in global namespace

[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkEventPlayable : PlayableAsset, ITimelineClipAsset
{
	public Event akEvent; //Field offset: 0x18
	[SerializeField]
	private AkCurveInterpolation blendInCurve; //Field offset: 0x20
	[SerializeField]
	private AkCurveInterpolation blendOutCurve; //Field offset: 0x24
	[SerializeField]
	private ExposedReference<GameObject> emitterObjectRef; //Field offset: 0x28
	public float eventDurationMax; //Field offset: 0x38
	public float eventDurationMin; //Field offset: 0x3C
	public TimelineClip owningClip; //Field offset: 0x40
	[SerializeField]
	private bool retriggerEvent; //Field offset: 0x48
	public bool UseWwiseEventDuration; //Field offset: 0x49
	[SerializeField]
	private bool StopEventAtClipEnd; //Field offset: 0x4A

	private override ClipCaps UnityEngine.Timeline.ITimelineClipAsset.clipCaps
	{
		private get { } //Length: 6
	}

	public AkEventPlayable() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	private override ClipCaps UnityEngine.Timeline.ITimelineClipAsset.get_clipCaps() { }

}

