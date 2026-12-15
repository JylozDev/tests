namespace Game.Battle.EntityModel.Vehicles.Views;

public class VehicleEntityView : MonoBehaviour
{
	[CompilerGenerated]
	[Header("Colliders")]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Collider <Collider>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Collider <TrunkCollider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Collider <HoodCollider>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Collider <UnderCarriageCollider>k__BackingField; //Field offset: 0x40
	[SerializeField]
	public Collider[] _colliders; //Field offset: 0x48
	[Header("Doors")]
	[SerializeField]
	public TweenAnimation[] doorsAnim; //Field offset: 0x50
	[CompilerGenerated]
	[Header("Common")]
	[SerializeField]
	private VehicleMarkerRootView <MarkerRoot>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("Trunk")]
	[SerializeField]
	private TargetObjectView <TrunkTargetObjectView>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Transform <TrunkMarkerParent>k__BackingField; //Field offset: 0x70
	[SerializeField]
	public TweenGroup _trunkAnimation; //Field offset: 0x78
	[Header("Upgrades")]
	[SerializeField]
	public Renderer[] _insideHoodRenderers; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <HoodTargetObjectView>k__BackingField; //Field offset: 0x88
	[SerializeField]
	public TweenGroup _hoodAnimation; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <UndercarriageTargetObjectView>k__BackingField; //Field offset: 0x98
	public bool _isTrunkOpened; //Field offset: 0xA0
	public bool _isHoodOpened; //Field offset: 0xA1
	public HashSet<Collider> Colliders; //Field offset: 0xA8
	private UnityRaycastTargetObject _trunkTarget; //Field offset: 0xB0
	private UnityRaycastTargetObject _hoodTarget; //Field offset: 0xB8
	private UnityRaycastTargetObject _underTarget; //Field offset: 0xC0

	public private Collider Collider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool HasHood
	{
		 get { } //Length: 77
	}

	public bool HasTrunk
	{
		 get { } //Length: 77
	}

	public bool HasUndercarriage
	{
		 get { } //Length: 77
	}

	public private Collider HoodCollider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView HoodTargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool IsHoodAnimationPlaying
	{
		 get { } //Length: 22
	}

	public private VehicleMarkerRootView MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Collider TrunkCollider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform TrunkMarkerParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TrunkTargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Collider UnderCarriageCollider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView UndercarriageTargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public VehicleEntityView() { }

	private void Awake() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	public bool get_HasHood() { }

	public bool get_HasTrunk() { }

	public bool get_HasUndercarriage() { }

	[CompilerGenerated]
	public Collider get_HoodCollider() { }

	[CompilerGenerated]
	public TargetObjectView get_HoodTargetObjectView() { }

	public bool get_IsHoodAnimationPlaying() { }

	[CompilerGenerated]
	public VehicleMarkerRootView get_MarkerRoot() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	public Collider get_TrunkCollider() { }

	[CompilerGenerated]
	public Transform get_TrunkMarkerParent() { }

	[CompilerGenerated]
	public TargetObjectView get_TrunkTargetObjectView() { }

	[CompilerGenerated]
	public Collider get_UnderCarriageCollider() { }

	[CompilerGenerated]
	public TargetObjectView get_UndercarriageTargetObjectView() { }

	public void PlayAnimDoor(int index) { }

	[CompilerGenerated]
	private void set_Collider(Collider value) { }

	[CompilerGenerated]
	private void set_HoodCollider(Collider value) { }

	[CompilerGenerated]
	private void set_HoodTargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(VehicleMarkerRootView value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_TrunkCollider(Collider value) { }

	[CompilerGenerated]
	private void set_TrunkMarkerParent(Transform value) { }

	[CompilerGenerated]
	private void set_TrunkTargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_UnderCarriageCollider(Collider value) { }

	[CompilerGenerated]
	private void set_UndercarriageTargetObjectView(TargetObjectView value) { }

	public void SetCameraCollisionActive(bool isActive) { }

	public void SetEnableInsideHoodRenderers(bool enable) { }

	public void SetHoodAnimationProgress(bool isHoodOpened, float progress) { }

	public void SetHoodOpened(bool isHoodOpened) { }

	public void SetTrunkAnimationProgress(bool isTrunkOpened, float progress) { }

	public void SetTrunkOpened(bool isTrunkOpened) { }

}

