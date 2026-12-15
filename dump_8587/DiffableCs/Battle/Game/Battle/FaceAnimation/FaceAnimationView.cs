namespace Game.Battle.FaceAnimation;

public class FaceAnimationView : MonoBehaviour, ISerializationCallbackReceiver
{
	private const float _maxBlendShapeWeight = 100; //Field offset: 0x0
	[SerializeField]
	private List<SkinnedMeshRenderer> _blendShapeRenderers; //Field offset: 0x20
	[SerializeField]
	private List<String> _blendShapes; //Field offset: 0x28
	[SerializeField]
	private float _inBlendDuration; //Field offset: 0x30
	[SerializeField]
	private float _outBlendDuration; //Field offset: 0x34
	[SerializeField]
	[Space]
	private List<String> _blinkBlendShapes; //Field offset: 0x38
	[SerializeField]
	private AnimationCurve _blinkCurve; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private Vector2 _blinkDelayRange; //Field offset: 0x48
	[SerializeField]
	[Space]
	private FaceIdleAnimation _idleAnimation; //Field offset: 0x50
	private Dictionary<String, Int32> _blendShapeNameToIndexes; //Field offset: 0x58
	private Single[] _startBlendShapeWeights; //Field offset: 0x60
	private Single[] _currentBlendShapeWeights; //Field offset: 0x68
	private Single[] _idleBlendShapeWeights; //Field offset: 0x70
	private float _blinkCurveDuration; //Field offset: 0x78
	private FaceAnimationViewDescription _faceAnimation; //Field offset: 0x80
	private bool _isPlaying; //Field offset: 0x88
	private float _time; //Field offset: 0x8C
	private float _blend; //Field offset: 0x90
	private float _blendDuration; //Field offset: 0x94
	private float _blinkTime; //Field offset: 0x98

	public FaceAnimationView() { }

	private void BlendToAnimation() { }

	private void BlendToIdle() { }

	private void Blink() { }

	private float EvaluateBlink() { }

	private bool IsVisible() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void Play(FaceAnimationViewDescription faceAnimation) { }

	private void ScheduleBlink() { }

	private void SetBlendShapeWeights() { }

	private void SetIdle() { }

	private void StartBlink() { }

	public void Stop() { }

	private void Update() { }

}

