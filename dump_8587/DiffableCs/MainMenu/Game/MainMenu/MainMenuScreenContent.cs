namespace Game.MainMenu;

public class MainMenuScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private KeyboardMouseMainMenuScreenContent <KeyboardMouse>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private TouchMainMenuScreenContent <Touch>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private AssetReference _scene; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <MainClick>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private SceneContent<MainMenuSceneView> <Scene>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private MainMenuLocalization <MainMenuLocalization>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private NicknameValidationDescription <NicknameValidationDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private CustomizerViewDescription <CustomizerViewDescription>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private FutureUpdatesViewDescription <FutureUpdatesViewDescription>k__BackingField; //Field offset: 0x58

	public private CustomizerViewDescription CustomizerViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private FutureUpdatesViewDescription FutureUpdatesViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private KeyboardMouseMainMenuScreenContent KeyboardMouse
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event MainClick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MainMenuLocalization MainMenuLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NicknameValidationDescription NicknameValidationDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SceneContent<MainMenuSceneView> Scene
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TouchMainMenuScreenContent Touch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MainMenuScreenContent() { }

	[CompilerGenerated]
	public CustomizerViewDescription get_CustomizerViewDescription() { }

	[CompilerGenerated]
	public FutureUpdatesViewDescription get_FutureUpdatesViewDescription() { }

	[CompilerGenerated]
	public KeyboardMouseMainMenuScreenContent get_KeyboardMouse() { }

	[CompilerGenerated]
	public Event get_MainClick() { }

	[CompilerGenerated]
	public MainMenuLocalization get_MainMenuLocalization() { }

	[CompilerGenerated]
	public NicknameValidationDescription get_NicknameValidationDescription() { }

	[CompilerGenerated]
	public SceneContent<MainMenuSceneView> get_Scene() { }

	[CompilerGenerated]
	public TouchMainMenuScreenContent get_Touch() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CustomizerViewDescription(CustomizerViewDescription value) { }

	[CompilerGenerated]
	private void set_FutureUpdatesViewDescription(FutureUpdatesViewDescription value) { }

	[CompilerGenerated]
	private void set_KeyboardMouse(KeyboardMouseMainMenuScreenContent value) { }

	[CompilerGenerated]
	private void set_MainClick(Event value) { }

	[CompilerGenerated]
	private void set_MainMenuLocalization(MainMenuLocalization value) { }

	[CompilerGenerated]
	private void set_NicknameValidationDescription(NicknameValidationDescription value) { }

	[CompilerGenerated]
	private void set_Scene(SceneContent<MainMenuSceneView> value) { }

	[CompilerGenerated]
	private void set_Touch(TouchMainMenuScreenContent value) { }

}

