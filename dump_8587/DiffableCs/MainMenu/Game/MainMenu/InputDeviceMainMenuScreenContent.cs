namespace Game.MainMenu;

public abstract class InputDeviceMainMenuScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	protected AssetReference _mainMenuDialogView; //Field offset: 0x18
	[SerializeField]
	protected AssetReference _characterCustomizationDialogView; //Field offset: 0x20
	[SerializeField]
	private AssetReference _futureUpdatesDialogView; //Field offset: 0x28
	[SerializeField]
	private AssetReference _futureUpdatesPanelView; //Field offset: 0x30
	[CompilerGenerated]
	private LoadedComponentContent<FutureUpdatesDialogView> <FutureUpdatesDialogView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private LoadedComponentContent<FutureUpdatesPanelView> <FutureUpdatesPanelView>k__BackingField; //Field offset: 0x40

	public private LoadedComponentContent<FutureUpdatesDialogView> FutureUpdatesDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<FutureUpdatesPanelView> FutureUpdatesPanelView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected InputDeviceMainMenuScreenContent() { }

	[CompilerGenerated]
	public LoadedComponentContent<FutureUpdatesDialogView> get_FutureUpdatesDialogView() { }

	[CompilerGenerated]
	public LoadedComponentContent<FutureUpdatesPanelView> get_FutureUpdatesPanelView() { }

	protected override void InnerOnAfterDeserialize() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_FutureUpdatesDialogView(LoadedComponentContent<FutureUpdatesDialogView> value) { }

	[CompilerGenerated]
	private void set_FutureUpdatesPanelView(LoadedComponentContent<FutureUpdatesPanelView> value) { }

}

