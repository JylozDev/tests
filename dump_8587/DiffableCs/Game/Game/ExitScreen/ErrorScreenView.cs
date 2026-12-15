namespace Game.ExitScreen;

public class ErrorScreenView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ButtonView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <CopyTextButton>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _description; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _copiedStatusObject; //Field offset: 0x38
	private string _copyText; //Field offset: 0x40
	private InputAction _submitInputAction; //Field offset: 0x48
	private Action _submitAction; //Field offset: 0x50
	private bool _isTriggered; //Field offset: 0x58

	public private ClickButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView CopyTextButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ErrorScreenView() { }

	[CompilerGenerated]
	public ClickButtonView get_ButtonView() { }

	[CompilerGenerated]
	public ClickButtonView get_CopyTextButton() { }

	public void Hide() { }

	[CompilerGenerated]
	private void set_ButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_CopyTextButton(ClickButtonView value) { }

	public void Show(string error, string copyText, InputAction submitInputAction, Action submitAction) { }

	public void Show(InputAction submitInputAction, Action submitAction) { }

	private void Update() { }

}

