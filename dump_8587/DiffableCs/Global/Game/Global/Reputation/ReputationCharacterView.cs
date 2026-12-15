namespace Game.Global.Reputation;

public class ReputationCharacterView : MonoBehaviour, IDitheringView, ICustomizationCharacterView
{
	[CompilerGenerated]
	[SerializeField]
	private CharacterCustomizationView <Character>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ReputationRotationView <RotateView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CustomizeCharacterAnimationView <Animator>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Transform <WeaponParent>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private uint _defaultLayer; //Field offset: 0x40
	[SerializeField]
	private uint _lightLayer; //Field offset: 0x44
	private bool _ditheringEnabled; //Field offset: 0x48
	private Nullable<Single> _ditheringAlpha; //Field offset: 0x4C
	private List<Renderer> _shadowCastRenderers; //Field offset: 0x58
	private List<Renderer> _notShadowCastRenderers; //Field offset: 0x60

	public private CustomizeCharacterAnimationView Animator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CharacterCustomizationView Character
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReputationRotationView RotateView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform WeaponParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ReputationCharacterView() { }

	private void Awake() { }

	private void DisableDithering(Material material) { }

	public override void DisableDithering() { }

	private void DisableLightProbesBufferUsed(Material material) { }

	private void EnableDitheringWithAlpha(Material material) { }

	public override void EnableDitheringWithAlpha(float alpha) { }

	[CompilerGenerated]
	public CustomizeCharacterAnimationView get_Animator() { }

	[CompilerGenerated]
	public CharacterCustomizationView get_Character() { }

	[CompilerGenerated]
	public ReputationRotationView get_RotateView() { }

	[CompilerGenerated]
	public Transform get_WeaponParent() { }

	private void InitializeRenderers() { }

	public override void InvalidateAlpha() { }

	private void OnCustomize() { }

	private void OnDecustomize() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_Animator(CustomizeCharacterAnimationView value) { }

	[CompilerGenerated]
	private void set_Character(CharacterCustomizationView value) { }

	[CompilerGenerated]
	private void set_RotateView(ReputationRotationView value) { }

	[CompilerGenerated]
	private void set_WeaponParent(Transform value) { }

	private void SetDithering() { }

	private void SetDitheringAlpha(Material material) { }

	public override void SetRendererActiveStates(bool isActive, bool isLight) { }

	public override void UpdateShadows(ShadowCastingMode shadowCastingMode) { }

}

