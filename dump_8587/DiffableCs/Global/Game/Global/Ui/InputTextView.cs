namespace Game.Global.UI;

public class InputTextView : MonoBehaviour
{
	internal class ActionIconHint
	{
		[SerializeField]
		public InputBattleActionsType Type; //Field offset: 0x10
		[SerializeField]
		public Sprite Icon; //Field offset: 0x18

		public ActionIconHint() { }

	}

	internal class IconHint
	{
		[SerializeField]
		public string InputControlPath; //Field offset: 0x10
		[SerializeField]
		public Sprite Icon; //Field offset: 0x18

		public IconHint() { }

	}

	private enum StateEnum : int
	{
		Letter = 0,
		Icon = 1,
		LetterHold = 2,
		IconHold = 3,
		Empty = 4,
	}

	[SerializeField]
	private int _longTextLength; //Field offset: 0x20
	[SerializeField]
	private int _shortTextFontSize; //Field offset: 0x24
	[SerializeField]
	private int _longTextFontSize; //Field offset: 0x28
	[SerializeField]
	private InputBattleActionsType _actionType; //Field offset: 0x2C
	[SerializeField]
	private int _bindingIndex; //Field offset: 0x30
	[SerializeField]
	private int _alternativeBindingIndex; //Field offset: 0x34
	[SerializeField]
	private TMP_Text _text; //Field offset: 0x38
	[SerializeField]
	private Image _iconImage; //Field offset: 0x40
	[SerializeField]
	private StateGroup _state; //Field offset: 0x48
	[SerializeField]
	private List<IconHint> _inputIcons; //Field offset: 0x50
	[SerializeField]
	private List<ActionIconHint> _actionIcons; //Field offset: 0x58
	private InputAction _inputAction; //Field offset: 0x60
	private string _oldBindingPath; //Field offset: 0x68
	private bool _oldIsHold; //Field offset: 0x70
	private readonly Dictionary<String, Sprite> _inputIconCache; //Field offset: 0x78
	private readonly Dictionary<InputBattleActionsType, Sprite> _actionIconCache; //Field offset: 0x80

	public InputTextView() { }

	private void InputBindsChanged() { }

	private void OnDestroy() { }

	public void SetupAction(InputAction action) { }

	private void Start() { }

}

