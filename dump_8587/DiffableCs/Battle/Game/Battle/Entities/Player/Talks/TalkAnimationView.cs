namespace Game.Battle.Entities.Player.Talks;

public class TalkAnimationView : MonoBehaviour
{
	private static readonly int _talk; //Field offset: 0x0
	private static readonly int _talkIndex; //Field offset: 0x4
	private static readonly Int32[] _talkSpeeds; //Field offset: 0x8
	[SerializeField]
	private Animator _animator; //Field offset: 0x20
	[SerializeField]
	private AnimationClip[] _clipsForOverride; //Field offset: 0x28
	private readonly List<KeyValuePair`2<AnimationClip, AnimationClip>> _overrides; //Field offset: 0x30
	private AnimatorOverrideController _controller; //Field offset: 0x38
	private int _togglingIndex; //Field offset: 0x40

	private static TalkAnimationView() { }

	public TalkAnimationView() { }

	private void Awake() { }

	private void OnDestroy() { }

	public void Play(AnimationClip clip, float bodySpeed = 1) { }

	public void Stop() { }

}

