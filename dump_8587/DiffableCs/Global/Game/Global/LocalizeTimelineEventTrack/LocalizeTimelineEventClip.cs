namespace Game.Global.LocalizeTimelineEventTrack;

public class LocalizeTimelineEventClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	private Event _defaultEvent; //Field offset: 0x18
	[SerializeField]
	private List<LocalizeTimelineEventEntry> _localizedEvents; //Field offset: 0x20
	[SerializeField]
	private bool _stopEventAtClipEnd; //Field offset: 0x28

	public override ClipCaps clipCaps
	{
		 get { } //Length: 3
	}

	public virtual double duration
	{
		 get { } //Length: 9
	}

	public LocalizeTimelineEventClip() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	public override ClipCaps get_clipCaps() { }

	public virtual double get_duration() { }

	public Event GetEvent() { }

}

