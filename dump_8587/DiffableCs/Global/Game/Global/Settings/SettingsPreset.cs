namespace Game.Global.Settings;

[CreateAssetMenu(fileName = "SettingsPreset", menuName = "ScriptableObjects/Settings/SettingsPreset", order = 0)]
public class SettingsPreset : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GraphicsSettingsPreset <.cctor>b__71_0(SettingsPreset p) { }

		internal GraphicsSettingsPreset <.cctor>b__71_1(SettingsPreset p) { }

		internal GraphicsSettingsPreset <.cctor>b__71_2(SettingsPreset p) { }

		internal GraphicsSettingsPreset <.cctor>b__71_3(SettingsPreset p) { }

		internal GraphicsSettingsPreset <.cctor>b__71_4(SettingsPreset p) { }

		internal GraphicsSettingsPreset <.cctor>b__71_5(SettingsPreset p) { }

	}

	private static readonly Dictionary<SettingsQualityDescription, Func`2<SettingsPreset, GraphicsSettingsPreset>> _presetsByQuality; //Field offset: 0x0
	[CompilerGenerated]
	[Header("Game")]
	[SerializeField]
	private GameSettingsPreset <GameSettings>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private TutorialSettingsPreset <TutorialSettings>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private BattleAssistanceSettingsPreset <BattleAssistanceSettings>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PerformanceInfoSettingsPreset <PerformanceInfoSettings>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Header("Chat")]
	[SerializeField]
	private ChatSettingsPreset <ChatSettings>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private VoiceChatSettingsPreset <VoiceChatSettings>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Header("Social")]
	[SerializeField]
	private SocialSettingsPreset <SocialSettings>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Graphics")]
	[SerializeField]
	private IdentifiedProperty<SettingsQualityDescription> <DefaultSettingQuality>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private GraphicsSettingsPreset <Minimum>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private GraphicsSettingsPreset <Low>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private GraphicsSettingsPreset <Middle>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private GraphicsSettingsPreset <High>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private GraphicsSettingsPreset <Ultra>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Limits")]
	[SerializeField]
	private Vector2 <RenderScaleSettingRange>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <LODBiasSettingRange>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <VolumeRange>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <SensitivityRange>k__BackingField; //Field offset: 0x98

	public private BattleAssistanceSettingsPreset BattleAssistanceSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ChatSettingsPreset ChatSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<SettingsQualityDescription> DefaultSettingQuality
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameSettingsPreset GameSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GraphicsSettingsPreset High
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 LODBiasSettingRange
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private GraphicsSettingsPreset Low
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GraphicsSettingsPreset Middle
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GraphicsSettingsPreset Minimum
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PerformanceInfoSettingsPreset PerformanceInfoSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 RenderScaleSettingRange
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private Vector2 SensitivityRange
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private SocialSettingsPreset SocialSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TutorialSettingsPreset TutorialSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GraphicsSettingsPreset Ultra
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private VoiceChatSettingsPreset VoiceChatSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 VolumeRange
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static SettingsPreset() { }

	public SettingsPreset() { }

	[CompilerGenerated]
	public BattleAssistanceSettingsPreset get_BattleAssistanceSettings() { }

	[CompilerGenerated]
	public ChatSettingsPreset get_ChatSettings() { }

	[CompilerGenerated]
	public IdentifiedProperty<SettingsQualityDescription> get_DefaultSettingQuality() { }

	[CompilerGenerated]
	public GameSettingsPreset get_GameSettings() { }

	[CompilerGenerated]
	private GraphicsSettingsPreset get_High() { }

	[CompilerGenerated]
	public Vector2 get_LODBiasSettingRange() { }

	[CompilerGenerated]
	private GraphicsSettingsPreset get_Low() { }

	[CompilerGenerated]
	private GraphicsSettingsPreset get_Middle() { }

	[CompilerGenerated]
	private GraphicsSettingsPreset get_Minimum() { }

	[CompilerGenerated]
	public PerformanceInfoSettingsPreset get_PerformanceInfoSettings() { }

	[CompilerGenerated]
	public Vector2 get_RenderScaleSettingRange() { }

	[CompilerGenerated]
	public Vector2 get_SensitivityRange() { }

	[CompilerGenerated]
	public SocialSettingsPreset get_SocialSettings() { }

	[CompilerGenerated]
	public TutorialSettingsPreset get_TutorialSettings() { }

	[CompilerGenerated]
	private GraphicsSettingsPreset get_Ultra() { }

	[CompilerGenerated]
	public VoiceChatSettingsPreset get_VoiceChatSettings() { }

	[CompilerGenerated]
	public Vector2 get_VolumeRange() { }

	public GraphicsSettingsPreset GetGraphicsSettingsPreset(SettingsQualityDescription graphicsSettingQuality) { }

	[CompilerGenerated]
	private void set_BattleAssistanceSettings(BattleAssistanceSettingsPreset value) { }

	[CompilerGenerated]
	private void set_ChatSettings(ChatSettingsPreset value) { }

	[CompilerGenerated]
	private void set_DefaultSettingQuality(IdentifiedProperty<SettingsQualityDescription> value) { }

	[CompilerGenerated]
	private void set_GameSettings(GameSettingsPreset value) { }

	[CompilerGenerated]
	private void set_High(GraphicsSettingsPreset value) { }

	[CompilerGenerated]
	private void set_LODBiasSettingRange(Vector2 value) { }

	[CompilerGenerated]
	private void set_Low(GraphicsSettingsPreset value) { }

	[CompilerGenerated]
	private void set_Middle(GraphicsSettingsPreset value) { }

	[CompilerGenerated]
	private void set_Minimum(GraphicsSettingsPreset value) { }

	[CompilerGenerated]
	private void set_PerformanceInfoSettings(PerformanceInfoSettingsPreset value) { }

	[CompilerGenerated]
	private void set_RenderScaleSettingRange(Vector2 value) { }

	[CompilerGenerated]
	private void set_SensitivityRange(Vector2 value) { }

	[CompilerGenerated]
	private void set_SocialSettings(SocialSettingsPreset value) { }

	[CompilerGenerated]
	private void set_TutorialSettings(TutorialSettingsPreset value) { }

	[CompilerGenerated]
	private void set_Ultra(GraphicsSettingsPreset value) { }

	[CompilerGenerated]
	private void set_VoiceChatSettings(VoiceChatSettingsPreset value) { }

	[CompilerGenerated]
	private void set_VolumeRange(Vector2 value) { }

}

