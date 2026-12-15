//Type is in global namespace

[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkEventPlayableBehavior : PlayableBehaviour
{
	[Flags]
	private enum Actions : int
	{
		None = 0,
		Playback = 1,
		Retrigger = 2,
		DelayedStop = 4,
		Seek = 8,
		FadeIn = 16,
		FadeOut = 32,
	}

	private const float alph = 0,05; //Field offset: 0x0
	private const int scrubPlaybackLengthMs = 100; //Field offset: 0x0
	private const uint CallbackFlags = 9; //Field offset: 0x0
	private float currentDuration; //Field offset: 0x10
	private float currentDurationProportion; //Field offset: 0x14
	private bool eventIsPlaying; //Field offset: 0x18
	private bool fadeinTriggered; //Field offset: 0x19
	private bool fadeoutTriggered; //Field offset: 0x1A
	private float previousEventStartTime; //Field offset: 0x1C
	private Actions requiredActions; //Field offset: 0x20
	public Event akEvent; //Field offset: 0x28
	public float eventDurationMax; //Field offset: 0x30
	public float eventDurationMin; //Field offset: 0x34
	public float blendInDuration; //Field offset: 0x38
	public float blendOutDuration; //Field offset: 0x3C
	public float easeInDuration; //Field offset: 0x40
	public float easeOutDuration; //Field offset: 0x44
	public AkCurveInterpolation blendInCurve; //Field offset: 0x48
	public AkCurveInterpolation blendOutCurve; //Field offset: 0x4C
	public GameObject eventObject; //Field offset: 0x50
	public bool retriggerEvent; //Field offset: 0x58
	private bool wasScrubbingAndRequiresRetrigger; //Field offset: 0x59
	public bool StopEventAtClipEnd; //Field offset: 0x5A
	public bool overrideTrackEmitterObject; //Field offset: 0x5B

	public AkEventPlayableBehavior() { }

	private void CallbackHandler(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info) { }

	private void CheckForFadeInFadeOut(Playable playable) { }

	private void CheckForFadeOut(Playable playable, double currentClipTime) { }

	private float GetProportionalTime(Playable playable) { }

	private bool IsScrubbing(FrameData info) { }

	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	private void PlayEvent() { }

	private bool PostEvent() { }

	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	private void RetriggerEvent(Playable playable) { }

	private float SeekToTime(Playable playable) { }

	private bool ShouldPlay(Playable playable) { }

	private void StopEvent(int transition = 0) { }

	private void TriggerFadeIn(Playable playable) { }

	private void TriggerFadeOut(Playable playable) { }

}

