namespace Game.Battle;

public class StartGameScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private KeyboardMouseStartGameScreenContent <KeyboardMouseStartGameScreenContent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private TouchStartGameScreenContent <TouchStartGameScreenContent>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private AssetReference _customizationScene; //Field offset: 0x28
	[SerializeField]
	private Bank _gameStartBank; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private string <LocationId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private string <BattleModeId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private NicknameValidationDescription <NicknameValidationDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Text <EditNicknameTitle>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private SceneContent<CharacterCustomizationSceneView> <CustomizationScene>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private SoundBankContent <GameStartBankContent>k__BackingField; //Field offset: 0x60

	public private string BattleModeId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SceneContent<CharacterCustomizationSceneView> CustomizationScene
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text EditNicknameTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SoundBankContent GameStartBankContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public KeyboardMouseStartGameScreenContent KeyboardMouseStartGameScreenContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private string LocationId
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

	public TouchStartGameScreenContent TouchStartGameScreenContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public StartGameScreenContent() { }

	[CompilerGenerated]
	public string get_BattleModeId() { }

	[CompilerGenerated]
	public SceneContent<CharacterCustomizationSceneView> get_CustomizationScene() { }

	[CompilerGenerated]
	public Text get_EditNicknameTitle() { }

	[CompilerGenerated]
	public SoundBankContent get_GameStartBankContent() { }

	[CompilerGenerated]
	public KeyboardMouseStartGameScreenContent get_KeyboardMouseStartGameScreenContent() { }

	[CompilerGenerated]
	public string get_LocationId() { }

	[CompilerGenerated]
	public NicknameValidationDescription get_NicknameValidationDescription() { }

	[CompilerGenerated]
	public TouchStartGameScreenContent get_TouchStartGameScreenContent() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BattleModeId(string value) { }

	[CompilerGenerated]
	private void set_CustomizationScene(SceneContent<CharacterCustomizationSceneView> value) { }

	[CompilerGenerated]
	private void set_EditNicknameTitle(Text value) { }

	[CompilerGenerated]
	private void set_GameStartBankContent(SoundBankContent value) { }

	[CompilerGenerated]
	public void set_KeyboardMouseStartGameScreenContent(KeyboardMouseStartGameScreenContent value) { }

	[CompilerGenerated]
	private void set_LocationId(string value) { }

	[CompilerGenerated]
	private void set_NicknameValidationDescription(NicknameValidationDescription value) { }

	[CompilerGenerated]
	public void set_TouchStartGameScreenContent(TouchStartGameScreenContent value) { }

}

