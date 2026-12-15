namespace Tattoo.UnlockAnimation;

public class CinemachineDollyMixer : PlayableBehaviour
{
	private IEnumerable<TimelineClip> _clips; //Field offset: 0x10
	private CinemachineTrackedDolly _trackedDolly; //Field offset: 0x18

	public CinemachineDollyMixer() { }

	public void InitializeClips(IEnumerable<TimelineClip> clips) { }

	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	private void SetPathPosition(float normalizedValue) { }

}

