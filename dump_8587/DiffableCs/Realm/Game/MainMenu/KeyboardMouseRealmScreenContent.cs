namespace Game.MainMenu;

public class KeyboardMouseRealmScreenContent : InputDeviceRealmScreenContent
{
	[SerializeField]
	private AssetReference _realmUiView; //Field offset: 0x80
	[SerializeField]
	private AssetReference _confiscationDialogView; //Field offset: 0x88
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardRealmUiView> <RealmUiView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private CachedLoadedComponentContent<KeyboardConfiscationPopupView> <ConfiscationDialogView>k__BackingField; //Field offset: 0x98

	public private CachedLoadedComponentContent<KeyboardConfiscationPopupView> ConfiscationDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<KeyboardRealmUiView> RealmUiView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public KeyboardMouseRealmScreenContent() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardConfiscationPopupView> get_ConfiscationDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<KeyboardRealmUiView> get_RealmUiView() { }

	protected virtual void InnerOnAfterDeserialize() { }

	[CompilerGenerated]
	private void set_ConfiscationDialogView(CachedLoadedComponentContent<KeyboardConfiscationPopupView> value) { }

	[CompilerGenerated]
	private void set_RealmUiView(CachedLoadedComponentContent<KeyboardRealmUiView> value) { }

}

