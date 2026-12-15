//Type is in global namespace

[HideInMenu]
[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(AkRTPCPlayable))]
[TrackColor(0.32, 0.13, 0.13)]
public class AkRTPCTrack : TrackAsset
{
	public RTPC Parameter; //Field offset: 0xA0

	public AkRTPCTrack() { }

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	public void OnValidate() { }

	public void setPlayableProperties() { }

}

