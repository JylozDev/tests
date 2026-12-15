namespace Game.Battle.Entities.Car;

public class CarEntityView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[FormerlySerializedAs("<Vehicle>k__BackingField")]
	[Header("Vehicle")]
	[SerializeField]
	private VehicleEntityView <VehicleEntity>k__BackingField; //Field offset: 0x20
	[SerializeField]
	public Transform _transform; //Field offset: 0x28
	[Header("Wheels")]
	[SerializeField]
	public Transform _flWheel; //Field offset: 0x30
	[SerializeField]
	public Transform _frWheel; //Field offset: 0x38
	[SerializeField]
	public Transform _blWheel; //Field offset: 0x40
	[SerializeField]
	public Transform _brWheel; //Field offset: 0x48
	[Header("BrakeSupport")]
	[SerializeField]
	public Transform _flWheelBrakeSupport; //Field offset: 0x50
	[SerializeField]
	public Transform _frWheelBrakeSupport; //Field offset: 0x58
	[SerializeField]
	public Transform _blWheelBrakeSupport; //Field offset: 0x60
	[SerializeField]
	public Transform _brWheelBrakeSupport; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private GameObject <BlSkidSoundEmitter>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private GameObject <BrSkidSoundEmitter>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Common")]
	[SerializeField]
	private VehicleAnimationView <CarAnimationView>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private TweenAnimation <SpoilerAnimation>k__BackingField; //Field offset: 0x88
	[Header("Vfx")]
	[SerializeField]
	public Transform FlWheelVfxSpawnPoint; //Field offset: 0x90
	[SerializeField]
	public Transform FrWheelVfxSpawnPoint; //Field offset: 0x98
	[SerializeField]
	public Transform BlWheelVfxSpawnPoint; //Field offset: 0xA0
	[SerializeField]
	public Transform BrWheelVfxSpawnPoint; //Field offset: 0xA8
	[SerializeField]
	public Transform ExhaustSmokeVfxSpawnPoint; //Field offset: 0xB0
	[CompilerGenerated]
	[Header("Light")]
	[SerializeField]
	private CarMaterialView <CarMaterialView>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private CarHeadlightsView <CarHeadlightsView>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Header("Soaking")]
	[SerializeField]
	private CarSoakingView <CarSoakingView>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[Header("Presentation")]
	[SerializeField]
	private CinemachineVirtualCamera <PresentationCamera>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[Header("Constraints")]
	[SerializeField]
	private ConstraintIslandComponent <SuspensionConstraints>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private LightProbeReceiver <LightProbeReceiver>k__BackingField; //Field offset: 0xE0
	[SerializeField]
	public TweenAnimation[] steeringWheelAdjustmentAnims; //Field offset: 0xE8
	private bool _isMaleDriver; //Field offset: 0xF0
	private Vector3 _flWheelStartLocalPosition; //Field offset: 0xF4
	private Vector3 _frWheelStartLocalPosition; //Field offset: 0x100
	private Vector3 _blWheelStartLocalPosition; //Field offset: 0x10C
	private Vector3 _brWheelStartLocalPosition; //Field offset: 0x118
	private Quaternion _flWheelStartLocalRotation; //Field offset: 0x124
	private Quaternion _frWheelStartLocalRotation; //Field offset: 0x134
	private Quaternion _blWheelStartLocalRotation; //Field offset: 0x144
	private Quaternion _brWheelStartLocalRotation; //Field offset: 0x154

	public private GameObject BlSkidSoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject BrSkidSoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private VehicleAnimationView CarAnimationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private CarHeadlightsView CarHeadlightsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarMaterialView CarMaterialView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarSoakingView CarSoakingView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool HasRearBrakes
	{
		 get { } //Length: 136
	}

	public private LightProbeReceiver LightProbeReceiver
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CinemachineVirtualCamera PresentationCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TweenAnimation SpoilerAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ConstraintIslandComponent SuspensionConstraints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private VehicleEntityView VehicleEntity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CarEntityView() { }

	private void Awake() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public GameObject get_BlSkidSoundEmitter() { }

	[CompilerGenerated]
	public GameObject get_BrSkidSoundEmitter() { }

	[CompilerGenerated]
	public VehicleAnimationView get_CarAnimationView() { }

	[CompilerGenerated]
	public CarHeadlightsView get_CarHeadlightsView() { }

	[CompilerGenerated]
	public CarMaterialView get_CarMaterialView() { }

	[CompilerGenerated]
	public CarSoakingView get_CarSoakingView() { }

	public bool get_HasRearBrakes() { }

	[CompilerGenerated]
	public LightProbeReceiver get_LightProbeReceiver() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_PresentationCamera() { }

	[CompilerGenerated]
	public TweenAnimation get_SpoilerAnimation() { }

	[CompilerGenerated]
	public ConstraintIslandComponent get_SuspensionConstraints() { }

	[CompilerGenerated]
	public VehicleEntityView get_VehicleEntity() { }

	[CompilerGenerated]
	private void set_BlSkidSoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_BrSkidSoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_CarAnimationView(VehicleAnimationView value) { }

	[CompilerGenerated]
	private void set_CarHeadlightsView(CarHeadlightsView value) { }

	[CompilerGenerated]
	private void set_CarMaterialView(CarMaterialView value) { }

	[CompilerGenerated]
	private void set_CarSoakingView(CarSoakingView value) { }

	[CompilerGenerated]
	private void set_LightProbeReceiver(LightProbeReceiver value) { }

	[CompilerGenerated]
	private void set_PresentationCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_SpoilerAnimation(TweenAnimation value) { }

	[CompilerGenerated]
	private void set_SuspensionConstraints(ConstraintIslandComponent value) { }

	[CompilerGenerated]
	private void set_VehicleEntity(VehicleEntityView value) { }

	public void SetBLBrakeSupport(in Vector3 position, in Quaternion orientation) { }

	public void SetBLWheelTransform(in Vector3 position, in Quaternion orientation) { }

	public void SetBRBrakeSupport(in Vector3 position, in Quaternion orientation) { }

	public void SetBRWheelTransform(in Vector3 position, in Quaternion orientation) { }

	public void SetDriverIsMale(bool isMale) { }

	public void SetFLBrakeSupport(in Vector3 position, in Quaternion orientation) { }

	public void SetFLWheelTransform(in Vector3 position, in Quaternion orientation) { }

	public void SetFRBrakeSupport(in Vector3 position, in Quaternion orientation) { }

	public void SetFRWheelTransform(in Vector3 position, in Quaternion orientation) { }

	public void SetPositionAndOrientation(in Vector3 position, in Quaternion orientation) { }

}

