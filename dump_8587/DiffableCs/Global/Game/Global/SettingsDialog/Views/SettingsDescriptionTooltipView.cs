namespace Game.Global.SettingsDialog.Views;

public class SettingsDescriptionTooltipView
{
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SettingDescriptionPanel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <SettingDescriptionTitle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <SettingDescriptionText>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GraphicsPalette <SettingDescriptionTitleGraphicsPalette>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private GraphicsPalette <SettingDescriptionTextGraphicsPalette>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private GameObject <ErrorDescriptionPanel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private PaletteColor <ActiveTextColor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <InactiveTextColor>k__BackingField; //Field offset: 0x48
	private GameObject _currentTooltip; //Field offset: 0x50
	private Nullable<Boolean> _interactable; //Field offset: 0x58

	private PaletteColor ActiveTextColor
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject ErrorDescriptionPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private PaletteColor InactiveTextColor
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SettingDescriptionPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent SettingDescriptionText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GraphicsPalette SettingDescriptionTextGraphicsPalette
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent SettingDescriptionTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GraphicsPalette SettingDescriptionTitleGraphicsPalette
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SettingsDescriptionTooltipView() { }

	[CompilerGenerated]
	private PaletteColor get_ActiveTextColor() { }

	[CompilerGenerated]
	public GameObject get_ErrorDescriptionPanel() { }

	[CompilerGenerated]
	private PaletteColor get_InactiveTextColor() { }

	[CompilerGenerated]
	public GameObject get_SettingDescriptionPanel() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_SettingDescriptionText() { }

	[CompilerGenerated]
	private GraphicsPalette get_SettingDescriptionTextGraphicsPalette() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_SettingDescriptionTitle() { }

	[CompilerGenerated]
	private GraphicsPalette get_SettingDescriptionTitleGraphicsPalette() { }

	public static SettingsElementView GetElementByPosition(SettingsElementView[] elementsView, Vector2 tapPosition) { }

	[CompilerGenerated]
	private void set_ActiveTextColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_ErrorDescriptionPanel(GameObject value) { }

	[CompilerGenerated]
	private void set_InactiveTextColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_SettingDescriptionPanel(GameObject value) { }

	[CompilerGenerated]
	private void set_SettingDescriptionText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_SettingDescriptionTextGraphicsPalette(GraphicsPalette value) { }

	[CompilerGenerated]
	private void set_SettingDescriptionTitle(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_SettingDescriptionTitleGraphicsPalette(GraphicsPalette value) { }

	private void SetDescriptionInteractableColor(bool interactable) { }

	private void SetErrorDescriptionActiveState(bool errorActiveSelf) { }

	public void ShowTooltip(SettingsElementView elementView) { }

}

