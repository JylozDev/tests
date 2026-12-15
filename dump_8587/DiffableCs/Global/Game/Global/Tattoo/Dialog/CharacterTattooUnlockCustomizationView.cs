namespace Game.Global.Tattoo.Dialog;

public class CharacterTattooUnlockCustomizationView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CharacterCustomizationView <CustomizationView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	[Space]
	private Renderer _headRenderer; //Field offset: 0x28
	[SerializeField]
	private Renderer _bodyRenderer; //Field offset: 0x30
	private MaterialPropertyBlock _materialPropertyBlock; //Field offset: 0x38
	private float _tattooUnlockAnimationProgress; //Field offset: 0x40

	public private CharacterCustomizationView CustomizationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterTattooUnlockCustomizationView() { }

	[CompilerGenerated]
	public CharacterCustomizationView get_CustomizationView() { }

	private void OnDisable() { }

	private void ResetRendererProperty(Renderer tattooRenderer) { }

	[CompilerGenerated]
	private void set_CustomizationView(CharacterCustomizationView value) { }

	public void SetTattooSubsegments(Texture2D mask, int count) { }

	private void SetTattooSubsegments(Renderer tattooRenderer, Texture2D mask, int count) { }

	public void SetTattooUnlockProgress(float unlockProgress) { }

	private void UpdateRendererProperty(Renderer tattooRenderer, float unlockProgress) { }

}

