//Type is in global namespace

[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(AkTimelineRtpcPlayable))]
[TrackColor(0.32, 0.13, 0.13)]
public class AkTimelineRtpcTrack : TrackAsset
{

	public AkTimelineRtpcTrack() { }

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount) { }

	public void OnValidate() { }

}

