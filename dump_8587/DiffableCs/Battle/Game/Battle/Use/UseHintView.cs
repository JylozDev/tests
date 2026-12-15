namespace Game.Battle.Use;

public class UseHintView : MonoBehaviour
{
	private const int _enable = 1; //Field offset: 0x0
	private const int _disable = 0; //Field offset: 0x0
	private Nullable<Boolean> _hasIcon; //Field offset: 0x20
	[SerializeField]
	private StateGroup _hintStatusStateGroup; //Field offset: 0x28
	[SerializeField]
	private StateGroup _selectedStateGroup; //Field offset: 0x30
	[SerializeField]
	private StateElementBase _viabilityStateGroup; //Field offset: 0x38
	[SerializeField]
	private LocalizeStringEvent _actionName; //Field offset: 0x40
	[SerializeField]
	private TMP_Text _iconTip; //Field offset: 0x48
	private string _icon; //Field offset: 0x50

	public UseHintView() { }

	public void SetHintName(LocalizedString action, string pictogram) { }

	public void SetHintStatus(bool active) { }

	public void SetSelectedState(bool isEnabled) { }

	public void SetVisible(bool isVisible) { }

}

