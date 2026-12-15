//Type is in global namespace

[HideInMenu]
[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(AkEventPlayable))]
[TrackColor(0.855, 0.8623, 0.87)]
public class AkEventTrack : TrackAsset
{

	public AkEventTrack() { }

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

}

