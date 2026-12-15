namespace Game.ExitScreen;

public class BanScreenView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ButtonView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <RulesButton>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _description; //Field offset: 0x30
	private InputAction _exitAction; //Field offset: 0x38
	private EndGameModel _endGameModel; //Field offset: 0x40
	private string _gameRulesUrl; //Field offset: 0x48

	public private ClickButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView RulesButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BanScreenView() { }

	[CompilerGenerated]
	public ClickButtonView get_ButtonView() { }

	[CompilerGenerated]
	public ClickButtonView get_RulesButton() { }

	[CompilerGenerated]
	private void set_ButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_RulesButton(ClickButtonView value) { }

	public void Show(string error, string gameRulesUrl, InputAction exitAction, EndGameModel endGameModel) { }

	private void Update() { }

}

