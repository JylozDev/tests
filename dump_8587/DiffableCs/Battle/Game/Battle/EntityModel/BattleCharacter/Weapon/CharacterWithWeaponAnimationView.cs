namespace Game.Battle.EntityModel.BattleCharacter.Weapon;

public class CharacterWithWeaponAnimationView : MonoBehaviour
{
	[SerializeField]
	public ManualBehaviourOrder _order; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private DistancesIKView <Distances>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PoseIKView <ArmedPose>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private PoseIKView <LeftElbowPose>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private PoseIKView <LeftWristsPose>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PoseIKView <RightWristPose>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private ForearmStraightenerView <LeftForearmStraightener>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LimbIKView <LeftHandIK>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private LimbIKView <RightHandIK>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private LimbIKView <LeftFootIK>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private LimbIKView <RightFootIK>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private LimbIKView <NeckIKView>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKView <ShotAnimationIK>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private CharacterWeaponMagazineView <MagazineView>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private DiscardTransformView <DiscardTransformView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Renderer <MockRenderer>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Transform <PhantomRightHand>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Transform <PhantomLeftElbow>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Transform <PhantomRightElbow>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKView <IdleWeaponAnimation>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private AnimatorIKWeightManager <IkWeightManager>k__BackingField; //Field offset: 0xC0

	public private PoseIKView ArmedPose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private DiscardTransformView DiscardTransformView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DistancesIKView Distances
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationIKView IdleWeaponAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimatorIKWeightManager IkWeightManager
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PoseIKView LeftElbowPose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LimbIKView LeftFootIK
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ForearmStraightenerView LeftForearmStraightener
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LimbIKView LeftHandIK
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIKView LeftWristsPose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CharacterWeaponMagazineView MagazineView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Renderer MockRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LimbIKView NeckIKView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform PhantomLeftElbow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform PhantomRightElbow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform PhantomRightHand
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LimbIKView RightFootIK
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LimbIKView RightHandIK
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PoseIKView RightWristPose
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationIKView ShotAnimationIK
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public CharacterWithWeaponAnimationView() { }

	[CompilerGenerated]
	public PoseIKView get_ArmedPose() { }

	[CompilerGenerated]
	public DiscardTransformView get_DiscardTransformView() { }

	[CompilerGenerated]
	public DistancesIKView get_Distances() { }

	[CompilerGenerated]
	public AnimationIKView get_IdleWeaponAnimation() { }

	[CompilerGenerated]
	public AnimatorIKWeightManager get_IkWeightManager() { }

	[CompilerGenerated]
	public PoseIKView get_LeftElbowPose() { }

	[CompilerGenerated]
	public LimbIKView get_LeftFootIK() { }

	[CompilerGenerated]
	public ForearmStraightenerView get_LeftForearmStraightener() { }

	[CompilerGenerated]
	public LimbIKView get_LeftHandIK() { }

	[CompilerGenerated]
	public PoseIKView get_LeftWristsPose() { }

	[CompilerGenerated]
	public CharacterWeaponMagazineView get_MagazineView() { }

	[CompilerGenerated]
	public Renderer get_MockRenderer() { }

	[CompilerGenerated]
	public LimbIKView get_NeckIKView() { }

	[CompilerGenerated]
	public Transform get_PhantomLeftElbow() { }

	[CompilerGenerated]
	public Transform get_PhantomRightElbow() { }

	[CompilerGenerated]
	public Transform get_PhantomRightHand() { }

	[CompilerGenerated]
	public LimbIKView get_RightFootIK() { }

	[CompilerGenerated]
	public LimbIKView get_RightHandIK() { }

	[CompilerGenerated]
	public PoseIKView get_RightWristPose() { }

	[CompilerGenerated]
	public AnimationIKView get_ShotAnimationIK() { }

	public void ManualUpdate() { }

	private void OverrideIKWeights() { }

	private void OverrideWeightedIK(IWeightedImpact weightedIk, TargetIK target) { }

	[CompilerGenerated]
	private void set_ArmedPose(PoseIKView value) { }

	[CompilerGenerated]
	private void set_DiscardTransformView(DiscardTransformView value) { }

	[CompilerGenerated]
	private void set_Distances(DistancesIKView value) { }

	[CompilerGenerated]
	private void set_IdleWeaponAnimation(AnimationIKView value) { }

	[CompilerGenerated]
	private void set_IkWeightManager(AnimatorIKWeightManager value) { }

	[CompilerGenerated]
	private void set_LeftElbowPose(PoseIKView value) { }

	[CompilerGenerated]
	private void set_LeftFootIK(LimbIKView value) { }

	[CompilerGenerated]
	private void set_LeftForearmStraightener(ForearmStraightenerView value) { }

	[CompilerGenerated]
	private void set_LeftHandIK(LimbIKView value) { }

	[CompilerGenerated]
	private void set_LeftWristsPose(PoseIKView value) { }

	[CompilerGenerated]
	private void set_MagazineView(CharacterWeaponMagazineView value) { }

	[CompilerGenerated]
	private void set_MockRenderer(Renderer value) { }

	[CompilerGenerated]
	private void set_NeckIKView(LimbIKView value) { }

	[CompilerGenerated]
	private void set_PhantomLeftElbow(Transform value) { }

	[CompilerGenerated]
	private void set_PhantomRightElbow(Transform value) { }

	[CompilerGenerated]
	private void set_PhantomRightHand(Transform value) { }

	[CompilerGenerated]
	private void set_RightFootIK(LimbIKView value) { }

	[CompilerGenerated]
	private void set_RightHandIK(LimbIKView value) { }

	[CompilerGenerated]
	private void set_RightWristPose(PoseIKView value) { }

	[CompilerGenerated]
	private void set_ShotAnimationIK(AnimationIKView value) { }

	public void SetDeath() { }

}

