namespace Tattoo.UnlockAnimation;

[TrackBindingType(typeof(TattooUnlockSceneView))]
[TrackClipType(typeof(TattooUnlockViewClip))]
[TrackColor(0.05, 0.05, 0.15)]
public class TattooUnlockViewTrack : TrackAsset
{

	public TattooUnlockViewTrack() { }

	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

}

