namespace Game.Global.LocalizeTimelineEventTrack;

public class LocalizeTimelineEventBehaviour : PlayableBehaviour
{
	public LocalizeTimelineEventClip Clip; //Field offset: 0x10
	public bool StopEventAtClipEnd; //Field offset: 0x18
	private GameObject _emitter; //Field offset: 0x20
	private bool _postRequested; //Field offset: 0x28
	private uint _playingId; //Field offset: 0x2C
	private EventCallback _eventCallback; //Field offset: 0x30

	public LocalizeTimelineEventBehaviour() { }

	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	private void OnEventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo) { }

	public virtual void OnPlayableDestroy(Playable playable) { }

	private void PostEvent() { }

	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	private void ResetPlayingId() { }

	private void StopEvent() { }

}

