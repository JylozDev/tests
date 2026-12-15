namespace Game.Battle.Laptop.ShopBuy;

public class TraderShowcaseView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <ScrollRect>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <ScrollToSlotViewport>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <AreaTransform>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Transform <ItemParent>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private InventoryProgressView <InventoryProgressView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private List<TraderCategoryHeaderView> <TierHeaderViews>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private int <CardsPerLine>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <CardSize>k__BackingField; //Field offset: 0x54
	[SerializeField]
	private float _cardSpacing; //Field offset: 0x5C
	[SerializeField]
	private float _tierHeaderHeight; //Field offset: 0x60
	[SerializeField]
	private float _tierHeaderToCardSpacing; //Field offset: 0x64
	[SerializeField]
	private float _cardToTierHeaderSpacing; //Field offset: 0x68
	[SerializeField]
	private GameObject _tierHeadersParent; //Field offset: 0x70

	public private RectTransform AreaTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 CardSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private int CardsPerLine
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private InventoryProgressView InventoryProgressView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform ItemParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ScrollRect ScrollRect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RectTransform ScrollToSlotViewport
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<TraderCategoryHeaderView> TierHeaderViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TraderShowcaseView() { }

	public void ActivateNextTierHeader(int groupIndex, int startLine, LocalizedString title, bool locked) { }

	[CompilerGenerated]
	public RectTransform get_AreaTransform() { }

	[CompilerGenerated]
	public Vector2 get_CardSize() { }

	[CompilerGenerated]
	public int get_CardsPerLine() { }

	[CompilerGenerated]
	public InventoryProgressView get_InventoryProgressView() { }

	[CompilerGenerated]
	public Transform get_ItemParent() { }

	[CompilerGenerated]
	public ScrollRect get_ScrollRect() { }

	[CompilerGenerated]
	public RectTransform get_ScrollToSlotViewport() { }

	[CompilerGenerated]
	public List<TraderCategoryHeaderView> get_TierHeaderViews() { }

	public Vector2 GetCardPosition(int slotIndex, int groupIndex) { }

	public int GetLinesCount(int cardsCount) { }

	private float GetRowStep() { }

	private float GetTierOffset(int groupIndex) { }

	public void ResetScroll() { }

	[CompilerGenerated]
	private void set_AreaTransform(RectTransform value) { }

	[CompilerGenerated]
	private void set_CardSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_CardsPerLine(int value) { }

	[CompilerGenerated]
	private void set_InventoryProgressView(InventoryProgressView value) { }

	[CompilerGenerated]
	private void set_ItemParent(Transform value) { }

	[CompilerGenerated]
	private void set_ScrollRect(ScrollRect value) { }

	[CompilerGenerated]
	private void set_ScrollToSlotViewport(RectTransform value) { }

	[CompilerGenerated]
	private void set_TierHeaderViews(List<TraderCategoryHeaderView> value) { }

	public void SetContentLines(int linesCount, int groupsCount) { }

	public void SetTierHeadersActive(bool active) { }

}

