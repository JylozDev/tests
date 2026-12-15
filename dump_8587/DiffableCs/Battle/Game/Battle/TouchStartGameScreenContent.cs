namespace Game.Battle;

[CreateAssetMenu(menuName = "Game/Battle/Touch Start Game Screen Content")]
public class TouchStartGameScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	protected AssetReference _characterCustomizationDialogView; //Field offset: 0x18
	[CompilerGenerated]
	private CachedLoadedComponentContent<TouchCharacterCustomizationDialogView> <CustomizationDialogView>k__BackingField; //Field offset: 0x20

	public private CachedLoadedComponentContent<TouchCharacterCustomizationDialogView> CustomizationDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TouchStartGameScreenContent() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<TouchCharacterCustomizationDialogView> get_CustomizationDialogView() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CustomizationDialogView(CachedLoadedComponentContent<TouchCharacterCustomizationDialogView> value) { }

}

