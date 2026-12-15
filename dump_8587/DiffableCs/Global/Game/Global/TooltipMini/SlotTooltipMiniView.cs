namespace Game.Global.TooltipMini;

public class SlotTooltipMiniView : MonoBehaviour
{
	private class BuyerBonusInfo
	{
		internal enum ActiveState : int
		{
			None = 0,
			Active = 1,
		}

		[SerializeField]
		public GameObject Container; //Field offset: 0x10
		[SerializeField]
		public TextLabel<String> Level; //Field offset: 0x18
		[SerializeField]
		public TextLabel<String> Percent; //Field offset: 0x20
		[SerializeField]
		public StateGroup ActiveGroup; //Field offset: 0x28

		public BuyerBonusInfo() { }

	}

	private class StatInfo
	{
		[SerializeField]
		public GameObject Container; //Field offset: 0x10
		[SerializeField]
		public LocalizeStringEvent Name; //Field offset: 0x18
		[SerializeField]
		public TextLabel<String> Value; //Field offset: 0x20

		public StatInfo() { }

	}

	private readonly Vector3[] _corners; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _itemName; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _itemNameSecond; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _itemNameThird; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI _itemDescription; //Field offset: 0x40
	[SerializeField]
	private StateElementBase _itemDescriptionState; //Field offset: 0x48
	[SerializeField]
	private TextMeshProUGUI _secondItemDescription; //Field offset: 0x50
	[SerializeField]
	private StateElementBase _secondItemDescriptionState; //Field offset: 0x58
	[SerializeField]
	private TextMeshProUGUI _itemDescriptionLeftLine; //Field offset: 0x60
	[SerializeField]
	private TextMeshProUGUI _itemDescriptionRightLine; //Field offset: 0x68
	[SerializeField]
	private TextMeshProUGUI _itemDescriptionSecondLeftLine; //Field offset: 0x70
	[SerializeField]
	private TextMeshProUGUI _itemDescriptionSecondRightLine; //Field offset: 0x78
	[SerializeField]
	private TextMeshProUGUI _itemDescriptionThirdLeftLine; //Field offset: 0x80
	[SerializeField]
	private TextMeshProUGUI _itemDescriptionThirdRightLine; //Field offset: 0x88
	[SerializeField]
	private GameObject _leftRightDescriptionContainer; //Field offset: 0x90
	[SerializeField]
	private GameObject _leftRightSecondDescriptionContainer; //Field offset: 0x98
	[SerializeField]
	private GameObject _leftRightThirdDescriptionContainer; //Field offset: 0xA0
	[SerializeField]
	private PaletteColor _leftRightColor; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private GameObject _statContainer; //Field offset: 0xB0
	[SerializeField]
	private StatInfo[] _statInfo; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private RectTransform _transform; //Field offset: 0xC0
	[SerializeField]
	private RectTransform[] _transformsForCorners; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private RectChangeListener <RectChangeListener>k__BackingField; //Field offset: 0xD0
	[SerializeField]
	[Space]
	private GameObject _buyerBonusHeader; //Field offset: 0xD8
	[SerializeField]
	private GameObject _buyerBonusPanel; //Field offset: 0xE0
	[SerializeField]
	private BuyerBonusInfo[] _buyerBonusInfo; //Field offset: 0xE8
	private GameObject _gameObject; //Field offset: 0xF0

	private GameObject CachedGameObject
	{
		private get { } //Length: 72
	}

	public private RectChangeListener RectChangeListener
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public SlotTooltipMiniView() { }

	public void Clear() { }

	private GameObject get_CachedGameObject() { }

	[CompilerGenerated]
	public RectChangeListener get_RectChangeListener() { }

	public ValueTuple<Vector2, Vector2> GetCorners() { }

	public Vector2 GetCurrentSize() { }

	private void GetLeftRightText(ValueTuple<String, String, Boolean>[] descriptions, out string leftText, out string rightText) { }

	[CompilerGenerated]
	private void set_RectChangeListener(RectChangeListener value) { }

	public void SetActive(bool isActive) { }

	public void SetBuyerBonuses(List<ValueTuple`3<String, String, Boolean>> data) { }

	public void SetDescription(ValueTuple<String, String, Boolean>[] descriptions) { }

	public void SetDescription(LocalizedString description, DescriptionState state = 0) { }

	private void SetLeftRightDescription(string leftDescriptions, string rightDescriptions) { }

	public void SetPosition(Vector2 position) { }

	public void SetSecondDescription(ValueTuple<String, String, Boolean>[] descriptions) { }

	private void SetSecondLeftRightDescription(string leftDescriptions, string rightDescriptions) { }

	public void SetSecondTitle(LocalizedString title) { }

	public void SetStats(List<ValueTuple`2<LocalizedString, String>> data) { }

	public void SetThirdDescription(ValueTuple<String, String, Boolean>[] descriptions) { }

	private void SetThirdLeftRightDescription(string leftDescriptions, string rightDescriptions) { }

	public void SetThirdTitle(LocalizedString title) { }

	public void SetTitle(LocalizedString title) { }

	public void SetTwoDescriptions(LocalizedString description, LocalizedString description2, DescriptionState state, DescriptionState state2) { }

	public void ShowBuyerBonusHeader() { }

}

