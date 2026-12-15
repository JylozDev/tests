//Type is in global namespace

[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkRTPCPlayable : PlayableAsset, ITimelineClipAsset
{
	public bool overrideTrackObject; //Field offset: 0x18
	public ExposedReference<GameObject> RTPCObject; //Field offset: 0x20
	public bool setRTPCGlobally; //Field offset: 0x30
	public AkRTPCPlayableBehaviour template; //Field offset: 0x38
	[CompilerGenerated]
	private RTPC <Parameter>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private TimelineClip <OwningClip>k__BackingField; //Field offset: 0x48

	public TimelineClip OwningClip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RTPC Parameter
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

	public AkRTPCPlayable() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	[CompilerGenerated]
	public TimelineClip get_OwningClip() { }

	[CompilerGenerated]
	public RTPC get_Parameter() { }

	[CompilerGenerated]
	public void set_OwningClip(TimelineClip value) { }

	[CompilerGenerated]
	public void set_Parameter(RTPC value) { }

	private override ClipCaps UnityEngine.Timeline.ITimelineClipAsset.get_clipCaps() { }

}

