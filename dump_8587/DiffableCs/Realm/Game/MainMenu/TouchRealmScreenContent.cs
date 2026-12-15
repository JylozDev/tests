namespace Game.MainMenu;

public class TouchRealmScreenContent : InputDeviceRealmScreenContent
{
	[SerializeField]
	private AssetReference _realmUiView; //Field offset: 0x80
	[SerializeField]
	private AssetReference _confiscationDialogView; //Field offset: 0x88
	[CompilerGenerated]
	private CachedLoadedComponentContent<TouchRealmUiView> <RealmUiView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private CachedLoadedComponentContent<ConfiscationPopupView> <ConfiscationDialogView>k__BackingField; //Field offset: 0x98

	public private CachedLoadedComponentContent<ConfiscationPopupView> ConfiscationDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CachedLoadedComponentContent<TouchRealmUiView> RealmUiView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public TouchRealmScreenContent() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ConfiscationPopupView> get_ConfiscationDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<TouchRealmUiView> get_RealmUiView() { }

	protected virtual void InnerOnAfterDeserialize() { }

	[CompilerGenerated]
	private void set_ConfiscationDialogView(CachedLoadedComponentContent<ConfiscationPopupView> value) { }

	[CompilerGenerated]
	private void set_RealmUiView(CachedLoadedComponentContent<TouchRealmUiView> value) { }

}

