namespace Game.Battle.EntityModel.Helicopter.Views;

public class HelicopterEntityView : MonoBehaviour
{
	[CompilerGenerated]
	[FormerlySerializedAs("<Vehicle>k__BackingField")]
	[Header("Vehicle")]
	[SerializeField]
	private VehicleEntityView <VehicleEntity>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private VehicleAnimationView <AnimationView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Common")]
	[SerializeField]
	private Transform <Transform>k__BackingField; //Field offset: 0x30
	[Header("Rotors")]
	[SerializeField]
	public HelicopterRotorView MainRotor; //Field offset: 0x38
	[SerializeField]
	public HelicopterRotorView SecondaryRotor; //Field offset: 0x40
	[SerializeField]
	public HelicopterBladeBlurView HelicopterBladeBlurView; //Field offset: 0x48
	[Header("Chassis")]
	[SerializeField]
	public HelicopterChassisView LeftChassis; //Field offset: 0x50
	[SerializeField]
	public HelicopterChassisView RightChassis; //Field offset: 0x58
	[CompilerGenerated]
	[Header("Materials")]
	[SerializeField]
	private HelicopterMaterialView <HelicopterMaterialView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private MaterialInstanceWrapper <MaterialInstanceProvider>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private LightProbeReceiver <LightProbeReceiver>k__BackingField; //Field offset: 0x70
	[Header("Vfx")]
	[SerializeField]
	public Transform LandingEffectPoint; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Presentation")]
	[SerializeField]
	private CinemachineVirtualCamera <PresentationCamera>k__BackingField; //Field offset: 0x80

	public private VehicleAnimationView AnimationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HelicopterMaterialView HelicopterMaterialView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LightProbeReceiver LightProbeReceiver
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MaterialInstanceWrapper MaterialInstanceProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CinemachineVirtualCamera PresentationCamera
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Transform Transform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private VehicleEntityView VehicleEntity
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HelicopterEntityView() { }

	[CompilerGenerated]
	public VehicleAnimationView get_AnimationView() { }

	[CompilerGenerated]
	public HelicopterMaterialView get_HelicopterMaterialView() { }

	[CompilerGenerated]
	public LightProbeReceiver get_LightProbeReceiver() { }

	[CompilerGenerated]
	public MaterialInstanceWrapper get_MaterialInstanceProvider() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_PresentationCamera() { }

	[CompilerGenerated]
	public Transform get_Transform() { }

	[CompilerGenerated]
	public VehicleEntityView get_VehicleEntity() { }

	[CompilerGenerated]
	private void set_AnimationView(VehicleAnimationView value) { }

	[CompilerGenerated]
	private void set_HelicopterMaterialView(HelicopterMaterialView value) { }

	[CompilerGenerated]
	private void set_LightProbeReceiver(LightProbeReceiver value) { }

	[CompilerGenerated]
	private void set_MaterialInstanceProvider(MaterialInstanceWrapper value) { }

	[CompilerGenerated]
	private void set_PresentationCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_Transform(Transform value) { }

	[CompilerGenerated]
	private void set_VehicleEntity(VehicleEntityView value) { }

	public void SetOrientation(in Quaternion orientation) { }

	public void SetPosition(in Vector3 position) { }

}

