namespace Game.Battle.Inventory;

public class ScrolledCellsUiView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <ScrollRect>k__BackingField; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Зона видимости слотов, для эффекта должна быть меньше, чем ViewPort у ScrollRect, если Rect слота не попадает в эту зону, то при его наполнении происходит прокрутка элемента до зоны видимости")]
	private RectTransform _scrollToSlotViewport; //Field offset: 0x28
	[SerializeField]
	private RectTransform _unlocked; //Field offset: 0x30
	[SerializeField]
	private RectTransform _takeOnly; //Field offset: 0x38
	[SerializeField]
	private RectTransform _locked; //Field offset: 0x40
	[SerializeField]
	private GameObject _tierHeadersParent; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private List<TraderCategoryHeaderView> <TraderTierHeaderViews>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private List<RectTransform> <TraderTierGrids>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Transform <ItemParent>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Transform <FrameParent>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Transform <RevealParent>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private float <CellSize>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <CellPadding>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[SerializeField]
	private float <TierVerticalPadding>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[SerializeField]
	private float <TierHeaderVerticalPadding>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private DropAreaView <DropAreaView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private DragShadowView <DragShadowView>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private InventoryProgressView <InventoryProgressView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <AreaTransform>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Vector2 <ContentRect>k__BackingField; //Field offset: 0xB0
	private RectTransform _scrollRect; //Field offset: 0xB8

	public private RectTransform AreaTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Vector2 CellPadding
	{
		[CompilerGenerated]
		 get { } //Length: 22
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private float CellSize
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector2 ContentRect
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private DragShadowView DragShadowView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DropAreaView DropAreaView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform FrameParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private RectTransform GetScrollRect
	{
		private get { } //Length: 161
	}

	public private InventoryProgressView InventoryProgressView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform ItemParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform RevealParent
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

	public RectTransform ScrollToSlotViewport
	{
		 get { } //Length: 127
	}

	public private float TierHeaderVerticalPadding
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float TierVerticalPadding
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private List<RectTransform> TraderTierGrids
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<TraderCategoryHeaderView> TraderTierHeaderViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ScrolledCellsUiView() { }

	[CompilerGenerated]
	internal static void <SetActiveTiersView>g__DisableComponentGameObject|71_0(Component component) { }

	public void ActivateNextGroupGrid(int groupIndex, int startLine, int lineCount) { }

	public void ActivateNextGroupHeader(int groupIndex, int startLine, LocalizedString title, bool locked) { }

	private void ForceRebindToScrollbar(bool enableScrollbarAfter) { }

	[CompilerGenerated]
	public RectTransform get_AreaTransform() { }

	[CompilerGenerated]
	public Vector2 get_CellPadding() { }

	[CompilerGenerated]
	public float get_CellSize() { }

	[CompilerGenerated]
	public Vector2 get_ContentRect() { }

	[CompilerGenerated]
	public DragShadowView get_DragShadowView() { }

	[CompilerGenerated]
	public DropAreaView get_DropAreaView() { }

	[CompilerGenerated]
	public Transform get_FrameParent() { }

	private RectTransform get_GetScrollRect() { }

	[CompilerGenerated]
	public InventoryProgressView get_InventoryProgressView() { }

	[CompilerGenerated]
	public Transform get_ItemParent() { }

	[CompilerGenerated]
	public Transform get_RevealParent() { }

	[CompilerGenerated]
	public ScrollRect get_ScrollRect() { }

	public RectTransform get_ScrollToSlotViewport() { }

	[CompilerGenerated]
	public float get_TierHeaderVerticalPadding() { }

	[CompilerGenerated]
	public float get_TierVerticalPadding() { }

	[CompilerGenerated]
	public List<RectTransform> get_TraderTierGrids() { }

	[CompilerGenerated]
	public List<TraderCategoryHeaderView> get_TraderTierHeaderViews() { }

	private int GetMaxVisibleLines() { }

	public void ResetScrollRect() { }

	[CompilerGenerated]
	private void set_AreaTransform(RectTransform value) { }

	[CompilerGenerated]
	private void set_CellPadding(Vector2 value) { }

	[CompilerGenerated]
	private void set_CellSize(float value) { }

	[CompilerGenerated]
	private void set_ContentRect(Vector2 value) { }

	[CompilerGenerated]
	private void set_DragShadowView(DragShadowView value) { }

	[CompilerGenerated]
	private void set_DropAreaView(DropAreaView value) { }

	[CompilerGenerated]
	private void set_FrameParent(Transform value) { }

	[CompilerGenerated]
	private void set_InventoryProgressView(InventoryProgressView value) { }

	[CompilerGenerated]
	private void set_ItemParent(Transform value) { }

	[CompilerGenerated]
	private void set_RevealParent(Transform value) { }

	[CompilerGenerated]
	private void set_ScrollRect(ScrollRect value) { }

	[CompilerGenerated]
	private void set_TierHeaderVerticalPadding(float value) { }

	[CompilerGenerated]
	private void set_TierVerticalPadding(float value) { }

	[CompilerGenerated]
	private void set_TraderTierGrids(List<RectTransform> value) { }

	[CompilerGenerated]
	private void set_TraderTierHeaderViews(List<TraderCategoryHeaderView> value) { }

	public void SetActiveTiersView(bool active) { }

	public void SetAreaSizeShowLinesWithCategory(int showLines, int categoryInex) { }

	public void SetLinesCount(int unlockedValue, int takeOnlyValue) { }

	public void ShowLines(bool show) { }

}

