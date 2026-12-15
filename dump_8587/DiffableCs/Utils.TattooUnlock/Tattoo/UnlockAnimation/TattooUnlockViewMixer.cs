namespace Tattoo.UnlockAnimation;

public class TattooUnlockViewMixer : PlayableBehaviour
{
	private IEnumerable<TimelineClip> _clips; //Field offset: 0x10

	public TattooUnlockViewMixer() { }

	public void InitializeClips(IEnumerable<TimelineClip> clips) { }

	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

}

