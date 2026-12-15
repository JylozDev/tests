namespace Game.Global.SkinCenter.Scene;

public class SkinCenterHeadRotationView : MonoBehaviour, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private readonly HashSet<SkinCenterCameraType> <ActiveCameraTypes>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HashSet<Int32> <ActiveAnimatorStates>k__BackingField; //Field offset: 0x28
	[SerializeField]
	public Quaternion NeckRotationOffset; //Field offset: 0x30
	[SerializeField]
	public Quaternion HeadRotationOffset; //Field offset: 0x40
	[SerializeField]
	public Vector3 EyesLookAtOffset; //Field offset: 0x50
	[SerializeField]
	public Vector3 EyelidsLookAtOffset; //Field offset: 0x5C
	[SerializeField]
	public bool EnableEyesIK; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Animator <Animator>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <BlendCurve>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private float <BlendDurationSeconds>k__BackingField; //Field offset: 0x80
	[Range(0, 1)]
	[SerializeField]
	private float _eyesIKInfluence; //Field offset: 0x84
	[SerializeField]
	private Transform _eyesLookAtSource; //Field offset: 0x88
	[SerializeField]
	private Transform _eyesLookAtTarget; //Field offset: 0x90
	[SerializeField]
	private List<SkinCenterCameraType> _activeCameraTypes; //Field offset: 0x98
	[SerializeField]
	private List<String> _activeAnimatorStates; //Field offset: 0xA0
	[SerializeField]
	private Transform _neckBone; //Field offset: 0xA8
	[SerializeField]
	private Transform _headBone; //Field offset: 0xB0
	[SerializeField]
	private Transform _eyeLeftBone; //Field offset: 0xB8
	[SerializeField]
	private Transform _eyelidLeftUpperBone; //Field offset: 0xC0
	[SerializeField]
	private Transform _eyelidLeftLowerBone; //Field offset: 0xC8
	[SerializeField]
	private Transform _eyeRightBone; //Field offset: 0xD0
	[SerializeField]
	private Transform _eyelidRightUpperBone; //Field offset: 0xD8
	[SerializeField]
	private Transform _eyelidRightLowerBone; //Field offset: 0xE0

	public HashSet<Int32> ActiveAnimatorStates
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<SkinCenterCameraType> ActiveCameraTypes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private Animator Animator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationCurve BlendCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float BlendDurationSeconds
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public SkinCenterHeadRotationView() { }

	[CompilerGenerated]
	public HashSet<Int32> get_ActiveAnimatorStates() { }

	[CompilerGenerated]
	public HashSet<SkinCenterCameraType> get_ActiveCameraTypes() { }

	[CompilerGenerated]
	public Animator get_Animator() { }

	[CompilerGenerated]
	public AnimationCurve get_BlendCurve() { }

	[CompilerGenerated]
	public float get_BlendDurationSeconds() { }

	private void LateUpdate() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Animator(Animator value) { }

	[CompilerGenerated]
	private void set_BlendCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_BlendDurationSeconds(float value) { }

}

