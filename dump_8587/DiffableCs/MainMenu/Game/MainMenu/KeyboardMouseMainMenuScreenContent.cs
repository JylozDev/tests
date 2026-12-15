namespace Game.MainMenu;

public class KeyboardMouseMainMenuScreenContent : InputDeviceMainMenuScreenContent
{
	[SerializeField]
	private AssetReference _shopPacksPageIndicatorView; //Field offset: 0x48
	[CompilerGenerated]
	private LoadedComponentContent<MainMenuDialogView> <MainMenuDialogView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private PooledLoadedComponentContent<PageIndicatorView> <ShopPacksPageIndicatorView>k__BackingField; //Field offset: 0x58

	public private LoadedComponentContent<MainMenuDialogView> MainMenuDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<PageIndicatorView> ShopPacksPageIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public KeyboardMouseMainMenuScreenContent() { }

	[CompilerGenerated]
	public LoadedComponentContent<MainMenuDialogView> get_MainMenuDialogView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<PageIndicatorView> get_ShopPacksPageIndicatorView() { }

	protected virtual void InnerOnAfterDeserialize() { }

	[CompilerGenerated]
	private void set_MainMenuDialogView(LoadedComponentContent<MainMenuDialogView> value) { }

	[CompilerGenerated]
	private void set_ShopPacksPageIndicatorView(PooledLoadedComponentContent<PageIndicatorView> value) { }

}

