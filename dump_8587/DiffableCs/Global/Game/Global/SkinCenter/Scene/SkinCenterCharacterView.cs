namespace Game.Global.SkinCenter.Scene;

public class SkinCenterCharacterView : MonoBehaviour, IDitheringView, ICustomizationCharacterView
{
	[CompilerGenerated]
	[SerializeField]
	private CharacterCustomizationView <Character>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CharacterSexDescription> <Sex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterRotationView <RotateView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterHeadRotationView <HeadRotationView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private CustomizeCharacterAnimationView <Animator>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private uint _defaultLayer; //Field offset: 0x48
	[SerializeField]
	private uint _lightLayer; //Field offset: 0x4C
	private bool _ditheringEnabled; //Field offset: 0x50
	private Nullable<Single> _ditheringAlpha; //Field offset: 0x54
	private List<Renderer> _shadowCastRenderers; //Field offset: 0x60
	private List<Renderer> _notShadowCastRenderers; //Field offset: 0x68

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

	public private SkinCenterHeadRotationView HeadRotationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterRotationView RotateView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<CharacterSexDescription> Sex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterCharacterView() { }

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
	public SkinCenterHeadRotationView get_HeadRotationView() { }

	[CompilerGenerated]
	public SkinCenterRotationView get_RotateView() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterSexDescription> get_Sex() { }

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
	private void set_HeadRotationView(SkinCenterHeadRotationView value) { }

	[CompilerGenerated]
	private void set_RotateView(SkinCenterRotationView value) { }

	[CompilerGenerated]
	private void set_Sex(IdentifiedProperty<CharacterSexDescription> value) { }

	private void SetDithering() { }

	private void SetDitheringAlpha(Material material) { }

	public override void SetRendererActiveStates(bool isActive, bool isLight) { }

	public override void UpdateShadows(ShadowCastingMode shadowCastingMode) { }

}

