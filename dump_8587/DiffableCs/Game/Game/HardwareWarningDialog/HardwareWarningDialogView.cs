namespace Game.HardwareWarningDialog;

public class HardwareWarningDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <QuitButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ContinueButton>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _description; //Field offset: 0x30

	public private ClickButtonView ContinueButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView QuitButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HardwareWarningDialogView() { }

	[CompilerGenerated]
	public ClickButtonView get_ContinueButton() { }

	[CompilerGenerated]
	public ClickButtonView get_QuitButton() { }

	[CompilerGenerated]
	private void set_ContinueButton(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_QuitButton(ClickButtonView value) { }

	public void SetActive(bool isActive) { }

	public void SetContinueInteractable(bool isInteractable) { }

	public void SetDescription(LocalizedString description) { }

}

