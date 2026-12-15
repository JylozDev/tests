//Type is in global namespace

[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(AkTimelineEventPlayable))]
[TrackColor(0.855, 0.8623, 0.87)]
public class AkTimelineEventTrack : TrackAsset
{

	public AkTimelineEventTrack() { }

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	public List<WwiseEventReference> GetEventReferences() { }

}

