namespace Game.ExitScreen;

public class MaintenanceScreenView : MonoBehaviour
{
	private static readonly DateTimeOffset _playtestStart; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ButtonView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _title; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _description; //Field offset: 0x30
	[SerializeField]
	private LocalizedString _playtestTitle; //Field offset: 0x38
	[SerializeField]
	private LocalizedString _playtestDescription; //Field offset: 0x40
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

	private static MaintenanceScreenView() { }

	public MaintenanceScreenView() { }

	[CompilerGenerated]
	public ClickButtonView get_ButtonView() { }

	[CompilerGenerated]
	private void set_ButtonView(ClickButtonView value) { }

	public void Show(InputAction submitInputAction, Action submitAction) { }

	private void Update() { }

}

