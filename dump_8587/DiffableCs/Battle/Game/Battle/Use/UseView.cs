namespace Game.Battle.Use;

public abstract class UseView : MonoBehaviour
{
	private const int _enable = 1; //Field offset: 0x0
	private const int _disable = 0; //Field offset: 0x0
	[SerializeField]
	private StateElementBase _targetState; //Field offset: 0x20
	[Header("Name")]
	[SerializeField]
	private LocalizeStringEvent _header; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _headerTmp; //Field offset: 0x30
	[SerializeField]
	private LocalizedString _nameWithTag; //Field offset: 0x38
	[SerializeField]
	private LocalizedString _parameterizedName; //Field offset: 0x40
	[SerializeField]
	private StateGroup _nameGroup; //Field offset: 0x48
	[SerializeField]
	private RareView _titleRareView; //Field offset: 0x50
	[SerializeField]
	private RareView _titleBackgroundRareView; //Field offset: 0x58
	[Header("Notification")]
	[SerializeField]
	private StateGroup _notificationStateGroup; //Field offset: 0x60
	[SerializeField]
	private LocalizeStringEvent _notificationText; //Field offset: 0x68
	[CompilerGenerated]
	[Header("Hint")]
	[SerializeField]
	private List<UseHintView> <UseHintViews>k__BackingField; //Field offset: 0x70
	[SerializeField]
	private HighlightAnimationView _useHighlighter; //Field offset: 0x78
	protected int _count; //Field offset: 0x80
	private StringVariable _clanTag; //Field offset: 0x88
	private StringVariable _nickname; //Field offset: 0x90
	private RectTransform _highlighterTransform; //Field offset: 0x98
	private Nullable<Int32> _lastPointerIndex; //Field offset: 0xA0

	public private List<UseHintView> UseHintViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected UseView() { }

	public void DisableTargetName() { }

	public void EnableTargetName(LocalizedString localizedString) { }

	public void EnableTargetName(string nickname, string clanTag) { }

	public void EnableTargetName(IVariable firstVariable, IVariable secondVariable) { }

	[CompilerGenerated]
	public List<UseHintView> get_UseHintViews() { }

	public void HidePointer() { }

	protected abstract void OnHintsCountChanged() { }

	[CompilerGenerated]
	private void set_UseHintViews(List<UseHintView> value) { }

	public void SetNotificationState(NotificationUseState state) { }

	public void SetNotificationText(LocalizedString text) { }

	public void SetRarity(RarityItem rarity) { }

	public void ShowByTarget(bool show) { }

	public void ShowHints(int count) { }

	public void ShowPointer(int index) { }

}

