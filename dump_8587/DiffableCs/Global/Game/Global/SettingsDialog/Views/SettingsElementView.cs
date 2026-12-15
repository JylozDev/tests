namespace Game.Global.SettingsDialog.Views;

public class SettingsElementView : MonoBehaviour
{
	[SerializeField]
	private Image _frame; //Field offset: 0x20
	[SerializeField]
	private RectTransform _currentRect; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <DescriptionText>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Title>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Selectable <Selectable>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private GameObject <AdvancedTooltip>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private GameObject <Error>k__BackingField; //Field offset: 0x50

	public private GameObject AdvancedTooltip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString DescriptionText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Selectable Selectable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SettingsElementView() { }

	public bool ContainsPoint(Vector2 point) { }

	[CompilerGenerated]
	public GameObject get_AdvancedTooltip() { }

	[CompilerGenerated]
	public LocalizedString get_DescriptionText() { }

	[CompilerGenerated]
	public GameObject get_Error() { }

	[CompilerGenerated]
	public Selectable get_Selectable() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Title() { }

	[CompilerGenerated]
	private void set_AdvancedTooltip(GameObject value) { }

	[CompilerGenerated]
	private void set_DescriptionText(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Error(GameObject value) { }

	[CompilerGenerated]
	private void set_Selectable(Selectable value) { }

	[CompilerGenerated]
	private void set_Title(LocalizeStringEvent value) { }

	public void SetAdvancedTooltip(GameObject advancedTooltip) { }

	public void SetEnabledFrame(bool frameEnabled) { }

}

