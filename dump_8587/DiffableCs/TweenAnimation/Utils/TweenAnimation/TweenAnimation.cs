namespace Utils.TweenAnimation;

public abstract class TweenAnimation : MonoBehaviour, ITweenAnimation
{
	public const int MaxProgress = 1; //Field offset: 0x0
	public const int MinProgress = 0; //Field offset: 0x0
	[SerializeField]
	private bool _autoPlay; //Field offset: 0x20
	[SerializeField]
	public AnimationCurve _curve; //Field offset: 0x28
	private bool _isReverted; //Field offset: 0x30
	private float _progress; //Field offset: 0x34
	private float _currentTime; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsPlaying>k__BackingField; //Field offset: 0x3C

	public override float Duration
	{
		 get { } //Length: 113
	}

	public private override bool IsPlaying
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override bool Loop
	{
		 get { } //Length: 36
	}

	public override bool LoopReverted
	{
		 get { } //Length: 36
	}

	public override bool PingPong
	{
		 get { } //Length: 36
	}

	public override bool PingPongReverted
	{
		 get { } //Length: 36
	}

	protected TweenAnimation() { }

	protected override void Awake() { }

	public override float get_Duration() { }

	[CompilerGenerated]
	public override bool get_IsPlaying() { }

	public override bool get_Loop() { }

	public override bool get_LoopReverted() { }

	public override bool get_PingPong() { }

	public override bool get_PingPongReverted() { }

	public float GetCurrentPlaybackTime() { }

	protected float GetLerpParam(float progress) { }

	private void LateUpdate() { }

	protected override void OnDestroy() { }

	private void OnEnable() { }

	public override void Play() { }

	private void PlayFromTime(float time) { }

	public override void PlayReversed() { }

	private void PlayReversedFromTime(float time) { }

	[CompilerGenerated]
	private void set_IsPlaying(bool value) { }

	protected abstract void SetAnimationProgress(float progress) { }

	public override void SetProgress(float progress) { }

	public override void Stop() { }

	public static void UpdateByTime(ITweenAnimation animation, float deltaTime, ref bool isReverted, ref float progress) { }

}

