namespace UnityEngine.Splines;

[AddComponentMenu("Splines/Spline Animate")]
[ExecuteInEditMode]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/animate-component.html")]
public class SplineAnimate : SplineComponent
{
	internal enum AlignmentMode : int
	{
		None = 0,
		SplineElement = 1,
		SplineObject = 2,
		World = 3,
	}

	internal enum EasingMode : int
	{
		None = 0,
		EaseIn = 1,
		EaseOut = 2,
		EaseInOut = 3,
	}

	internal enum LoopMode : int
	{
		Once = 0,
		Loop = 1,
		LoopEaseInOnce = 2,
		PingPong = 3,
	}

	internal enum Method : int
	{
		Time = 0,
		Speed = 1,
	}

	private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/animate-component.html"; //Field offset: 0x0
	internal static readonly string k_EmptyContainerError; //Field offset: 0x0
	[SerializeField]
	[Tooltip("The target spline to follow.")]
	private SplineContainer m_Target; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Enable to have the animation start when the GameObject first loads.")]
	private bool m_PlayOnAwake; //Field offset: 0x30
	[SerializeField]
	[Tooltip("The loop mode that the animation uses. Loop modes cause the animation to repeat after it finishes. The following loop modes are available:.\nOnce - Traverse the spline once and stop at the end.\nLoop Continuous - Traverse the spline continuously without stopping.\nEase In Then Continuous - Traverse the spline repeatedly without stopping. If Ease In easing is enabled, apply easing to the first loop only.\nPing Pong - Traverse the spline continuously without stopping and reverse direction after an end of the spline is reached.\n")]
	private LoopMode m_LoopMode; //Field offset: 0x34
	[SerializeField]
	[Tooltip("The method used to animate the GameObject along the spline.\nTime - The spline is traversed in a given amount of seconds.\nSpeed - The spline is traversed at a given maximum speed.")]
	private Method m_Method; //Field offset: 0x38
	[SerializeField]
	[Tooltip("The period of time that it takes for the GameObject to complete its animation along the spline.")]
	private float m_Duration; //Field offset: 0x3C
	[SerializeField]
	[Tooltip("The speed in meters/second that the GameObject animates along the spline at.")]
	private float m_MaxSpeed; //Field offset: 0x40
	[SerializeField]
	[Tooltip("The easing mode used when the GameObject animates along the spline.\nNone - Apply no easing to the animation. The animation speed is linear.\nEase In Only - Apply easing to the beginning of animation.\nEase Out Only - Apply easing to the end of animation.\nEase In-Out - Apply easing to the beginning and end of animation.\n")]
	private EasingMode m_EasingMode; //Field offset: 0x44
	[SerializeField]
	[Tooltip("The coordinate space that the GameObject's up and forward axes align to.")]
	private AlignmentMode m_AlignmentMode; //Field offset: 0x48
	[SerializeField]
	[Tooltip("Which axis of the GameObject is treated as the forward axis.")]
	private AlignAxis m_ObjectForwardAxis; //Field offset: 0x4C
	[SerializeField]
	[Tooltip("Which axis of the GameObject is treated as the up axis.")]
	private AlignAxis m_ObjectUpAxis; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Normalized distance [0;1] offset along the spline at which the GameObject should be placed when the animation begins.")]
	private float m_StartOffset; //Field offset: 0x54
	private float m_StartOffsetT; //Field offset: 0x58
	private bool m_PlayOnAwakeHandledForSession; //Field offset: 0x5C
	private float m_SplineLength; //Field offset: 0x60
	private bool m_Playing; //Field offset: 0x64
	private float m_NormalizedTime; //Field offset: 0x68
	private float m_ElapsedTime; //Field offset: 0x6C
	private SplinePath<Spline> m_SplinePath; //Field offset: 0x70
	[CompilerGenerated]
	private Action<Vector3, Quaternion> onUpdated; //Field offset: 0x78
	[CompilerGenerated]
	private Action<Vector3, Quaternion> Updated; //Field offset: 0x80
	private bool m_EndReached; //Field offset: 0x88
	[CompilerGenerated]
	private Action Completed; //Field offset: 0x90

	public event Action Completed
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	[Obsolete("Use Updated instead.", False)]
	public event Action<Vector3, Quaternion> onUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<Vector3, Quaternion> Updated
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	public AlignmentMode Alignment
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[Obsolete("Use Alignment instead.", False)]
	public AlignmentMode alignmentMode
	{
		 get { } //Length: 4
	}

	public Method AnimationMethod
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public SplineContainer Container
	{
		 get { } //Length: 5
		 set { } //Length: 763
	}

	[Obsolete("Use Duration instead.", False)]
	public float duration
	{
		 get { } //Length: 6
	}

	public float Duration
	{
		 get { } //Length: 6
		 set { } //Length: 26
	}

	public EasingMode Easing
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[Obsolete("Use Easing instead.", False)]
	public EasingMode easingMode
	{
		 get { } //Length: 4
	}

	[Obsolete("Use ElapsedTime instead.", False)]
	public float elapsedTime
	{
		 get { } //Length: 6
	}

	public float ElapsedTime
	{
		 get { } //Length: 6
		 set { } //Length: 40
	}

	[Obsolete("Use IsPlaying instead.", False)]
	public bool isPlaying
	{
		 get { } //Length: 5
	}

	public bool IsPlaying
	{
		 get { } //Length: 5
	}

	public LoopMode Loop
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[Obsolete("Use Loop instead.", False)]
	public LoopMode loopMode
	{
		 get { } //Length: 4
	}

	[Obsolete("Use MaxSpeed instead.", False)]
	public float maxSpeed
	{
		 get { } //Length: 6
	}

	public float MaxSpeed
	{
		 get { } //Length: 6
		 set { } //Length: 26
	}

	[Obsolete("Use AnimationMethod instead.", False)]
	public Method method
	{
		 get { } //Length: 4
	}

	[Obsolete("Use NormalizedTime instead.", False)]
	public float normalizedTime
	{
		 get { } //Length: 6
	}

	public float NormalizedTime
	{
		 get { } //Length: 6
		 set { } //Length: 92
	}

	[Obsolete("Use ObjectForwardAxis instead.", False)]
	public AlignAxis objectForwardAxis
	{
		 get { } //Length: 4
	}

	public AlignAxis ObjectForwardAxis
	{
		 get { } //Length: 4
		 set { } //Length: 90
	}

	[Obsolete("Use ObjectUpAxis instead.", False)]
	public AlignAxis objectUpAxis
	{
		 get { } //Length: 4
	}

	public AlignAxis ObjectUpAxis
	{
		 get { } //Length: 4
		 set { } //Length: 90
	}

	[Obsolete("Use PlayOnAwake instead.", False)]
	public bool playOnAwake
	{
		 get { } //Length: 5
	}

	public bool PlayOnAwake
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[Obsolete("Use Container instead.", False)]
	public SplineContainer splineContainer
	{
		 get { } //Length: 5
	}

	public float StartOffset
	{
		 get { } //Length: 6
		 set { } //Length: 165
	}

	internal float StartOffsetT
	{
		internal get { } //Length: 6
	}

	private static SplineAnimate() { }

	public SplineAnimate() { }

	[CompilerGenerated]
	public void add_Completed(Action value) { }

	[CompilerGenerated]
	public void add_onUpdated(Action<Vector3, Quaternion> value) { }

	[CompilerGenerated]
	public void add_Updated(Action<Vector3, Quaternion> value) { }

	private void Awake() { }

	private void CalculateDuration() { }

	private void CalculateMaxSpeed() { }

	private void CalculateNormalizedTime(float deltaTime) { }

	private float EaseInOutQuadratic(float t) { }

	private float EaseInQuadratic(float t) { }

	private float EaseOutQuadratic(float t) { }

	private void EvaluatePositionAndRotation(out Vector3 position, out Quaternion rotation) { }

	public AlignmentMode get_Alignment() { }

	public AlignmentMode get_alignmentMode() { }

	public Method get_AnimationMethod() { }

	public SplineContainer get_Container() { }

	public float get_duration() { }

	public float get_Duration() { }

	public EasingMode get_Easing() { }

	public EasingMode get_easingMode() { }

	public float get_elapsedTime() { }

	public float get_ElapsedTime() { }

	public bool get_isPlaying() { }

	public bool get_IsPlaying() { }

	public LoopMode get_Loop() { }

	public LoopMode get_loopMode() { }

	public float get_maxSpeed() { }

	public float get_MaxSpeed() { }

	public Method get_method() { }

	public float get_normalizedTime() { }

	public float get_NormalizedTime() { }

	public AlignAxis get_objectForwardAxis() { }

	public AlignAxis get_ObjectForwardAxis() { }

	public AlignAxis get_objectUpAxis() { }

	public AlignAxis get_ObjectUpAxis() { }

	public bool get_playOnAwake() { }

	public bool get_PlayOnAwake() { }

	public SplineContainer get_splineContainer() { }

	public float get_StartOffset() { }

	internal float get_StartOffsetT() { }

	internal float GetLoopInterpolation(bool offset) { }

	private bool IsNullOrEmptyContainer() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnSplineChange(Spline spline, int knotIndex, SplineModification modificationType) { }

	private void OnValidate() { }

	public void Pause() { }

	public void Play() { }

	private void RebuildSplinePath() { }

	internal void RecalculateAnimationParameters() { }

	[CompilerGenerated]
	public void remove_Completed(Action value) { }

	[CompilerGenerated]
	public void remove_onUpdated(Action<Vector3, Quaternion> value) { }

	[CompilerGenerated]
	public void remove_Updated(Action<Vector3, Quaternion> value) { }

	public void Restart(bool autoplay) { }

	public void set_Alignment(AlignmentMode value) { }

	public void set_AnimationMethod(Method value) { }

	public void set_Container(SplineContainer value) { }

	public void set_Duration(float value) { }

	public void set_Easing(EasingMode value) { }

	public void set_ElapsedTime(float value) { }

	public void set_Loop(LoopMode value) { }

	public void set_MaxSpeed(float value) { }

	public void set_NormalizedTime(float value) { }

	public void set_ObjectForwardAxis(AlignAxis value) { }

	public void set_ObjectUpAxis(AlignAxis value) { }

	public void set_PlayOnAwake(bool value) { }

	public void set_StartOffset(float value) { }

	private AlignAxis SetObjectAlignAxis(AlignAxis newValue, ref AlignAxis targetAxis, AlignAxis otherAxis) { }

	public void Update() { }

	private void UpdateEndReached(float previousTime, float currentDuration) { }

	private void UpdateStartOffsetT() { }

	private void UpdateTransform() { }

}

