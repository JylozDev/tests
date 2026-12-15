namespace Game.Battle.EntityModel.BattleCharacter.Weapon;

public class CharacterWeaponView : MonoBehaviour, IComponentContent
{
	internal enum OpticsState : int
	{
		Hip = 0,
		Aimed = 1,
	}

	private StateTransformInfo _cachedArmedState; //Field offset: 0x20
	private StateTransformInfo _cachedAimingState; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform <Muzzle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Transform <Extractor>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Transform <LeftHand>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private bool <HasMagazine>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Transform <Magazine>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private RendersVisibleView <RendersVisibleView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private BoxCollider <BoxCollider>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private StateElementBase <FirstPersonOpticsState>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private RecoilAnimationData <RecoilAnimationData>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKView <ShotAnimation>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private AnimationIKView <ReloadAnimation>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private DiscardTransformView <DiscardTransformView>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <CharactersGenderState>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private StateTransform <LeftHandTargetState>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private WeaponMaterialView <WeaponMaterialView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private WeaponInertiaData <WeaponInertiaData>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <AimOffset>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private WeaponViewData[] <WeaponViewData>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private MaterialInstanceWrapper <MaterialInstanceProvider>k__BackingField; //Field offset: 0xC8

	public private Vector3 AimOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private BoxCollider BoxCollider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateElementBase CharactersGenderState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DiscardTransformView DiscardTransformView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform Extractor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private StateElementBase FirstPersonOpticsState
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool HasMagazine
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Transform LeftHand
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateTransform LeftHandTargetState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform Magazine
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MaterialInstanceWrapper MaterialInstanceProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform Muzzle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RecoilAnimationData RecoilAnimationData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationIKView ReloadAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private RendersVisibleView RendersVisibleView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationIKView ShotAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private WeaponInertiaData WeaponInertiaData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private WeaponMaterialView WeaponMaterialView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private WeaponViewData[] WeaponViewData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public CharacterWeaponView() { }

	[CompilerGenerated]
	public Vector3 get_AimOffset() { }

	[CompilerGenerated]
	public BoxCollider get_BoxCollider() { }

	[CompilerGenerated]
	public StateElementBase get_CharactersGenderState() { }

	[CompilerGenerated]
	public DiscardTransformView get_DiscardTransformView() { }

	[CompilerGenerated]
	public Transform get_Extractor() { }

	[CompilerGenerated]
	private StateElementBase get_FirstPersonOpticsState() { }

	[CompilerGenerated]
	public bool get_HasMagazine() { }

	[CompilerGenerated]
	public Transform get_LeftHand() { }

	[CompilerGenerated]
	public StateTransform get_LeftHandTargetState() { }

	[CompilerGenerated]
	public Transform get_Magazine() { }

	[CompilerGenerated]
	public MaterialInstanceWrapper get_MaterialInstanceProvider() { }

	[CompilerGenerated]
	public Transform get_Muzzle() { }

	[CompilerGenerated]
	public RecoilAnimationData get_RecoilAnimationData() { }

	[CompilerGenerated]
	public AnimationIKView get_ReloadAnimation() { }

	[CompilerGenerated]
	public RendersVisibleView get_RendersVisibleView() { }

	[CompilerGenerated]
	public AnimationIKView get_ShotAnimation() { }

	[CompilerGenerated]
	public WeaponInertiaData get_WeaponInertiaData() { }

	[CompilerGenerated]
	public WeaponMaterialView get_WeaponMaterialView() { }

	[CompilerGenerated]
	public WeaponViewData[] get_WeaponViewData() { }

	public WeaponViewData GetWeaponViewData(AimModeDescription aimModeDescription) { }

	private void LateUpdate() { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_AimOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_BoxCollider(BoxCollider value) { }

	[CompilerGenerated]
	private void set_CharactersGenderState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_DiscardTransformView(DiscardTransformView value) { }

	[CompilerGenerated]
	private void set_Extractor(Transform value) { }

	[CompilerGenerated]
	private void set_FirstPersonOpticsState(StateElementBase value) { }

	[CompilerGenerated]
	private void set_HasMagazine(bool value) { }

	[CompilerGenerated]
	private void set_LeftHand(Transform value) { }

	[CompilerGenerated]
	private void set_LeftHandTargetState(StateTransform value) { }

	[CompilerGenerated]
	private void set_Magazine(Transform value) { }

	[CompilerGenerated]
	private void set_MaterialInstanceProvider(MaterialInstanceWrapper value) { }

	[CompilerGenerated]
	private void set_Muzzle(Transform value) { }

	[CompilerGenerated]
	private void set_RecoilAnimationData(RecoilAnimationData value) { }

	[CompilerGenerated]
	private void set_ReloadAnimation(AnimationIKView value) { }

	[CompilerGenerated]
	private void set_RendersVisibleView(RendersVisibleView value) { }

	[CompilerGenerated]
	private void set_ShotAnimation(AnimationIKView value) { }

	[CompilerGenerated]
	private void set_WeaponInertiaData(WeaponInertiaData value) { }

	[CompilerGenerated]
	private void set_WeaponMaterialView(WeaponMaterialView value) { }

	[CompilerGenerated]
	private void set_WeaponViewData(WeaponViewData[] value) { }

	public void SetAimingWeight(float weight) { }

	public void SetFirstPersonOpticsState(OpticsState state) { }

}

