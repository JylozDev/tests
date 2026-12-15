namespace Game.Battle;

[CreateAssetMenu(menuName = "Game/Battle/Keyboard Mouse Start Game Screen Content")]
public class KeyboardMouseStartGameScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	protected AssetReference _characterCustomizationDialogView; //Field offset: 0x18
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardCharacterCustomizationDialogView> <CustomizationDialogView>k__BackingField; //Field offset: 0x20

	public private CachedLoadedComponentContent<KeyboardCharacterCustomizationDialogView> CustomizationDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public KeyboardMouseStartGameScreenContent() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardCharacterCustomizationDialogView> get_CustomizationDialogView() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CustomizationDialogView(CachedLoadedComponentContent<KeyboardCharacterCustomizationDialogView> value) { }

}

