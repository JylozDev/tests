//Type is in global namespace

public class AkTimelineRtpcPlayable : PlayableAsset, ITimelineClipAsset
{
	public RTPC RTPC; //Field offset: 0x18
	public bool setGlobally; //Field offset: 0x20
	public AkTimelineRtpcPlayableBehaviour template; //Field offset: 0x28
	[CompilerGenerated]
	private TimelineClip <owningClip>k__BackingField; //Field offset: 0x30

	public TimelineClip owningClip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private override ClipCaps UnityEngine.Timeline.ITimelineClipAsset.clipCaps
	{
		private get { } //Length: 3
	}

	public AkTimelineRtpcPlayable() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject gameObject) { }

	[CompilerGenerated]
	public TimelineClip get_owningClip() { }

	[CompilerGenerated]
	public void set_owningClip(TimelineClip value) { }

	public void SetupClipDisplay() { }

	private override ClipCaps UnityEngine.Timeline.ITimelineClipAsset.get_clipCaps() { }

}

