namespace Tattoo.UnlockAnimation;

[TrackBindingType(typeof(CinemachineVirtualCamera), TrackBindingFlags::None (0))]
[TrackClipType(typeof(CinemachineDollyClip))]
[TrackColor(0.53, 0, 0.08)]
public class CinemachineDollyTrack : TrackAsset
{

	public CinemachineDollyTrack() { }

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

}

