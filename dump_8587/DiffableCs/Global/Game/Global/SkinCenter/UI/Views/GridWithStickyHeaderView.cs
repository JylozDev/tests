namespace Game.Global.SkinCenter.UI.Views;

public class GridWithStickyHeaderView : UIBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <Container>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Header>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ScrollWithStickyHeadersView <ScrollWithStickyHeaders>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GridLayoutGroup <GridLayoutGroup>k__BackingField; //Field offset: 0x38
	private RectTransform _headerRect; //Field offset: 0x40
	private Nullable<Boolean> _isActive; //Field offset: 0x48

	public private RectTransform Container
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GridLayoutGroup GridLayoutGroup
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private LocalizeStringEvent Header
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private ScrollWithStickyHeadersView ScrollWithStickyHeaders
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GridWithStickyHeaderView() { }

	[CompilerGenerated]
	public RectTransform get_Container() { }

	[CompilerGenerated]
	private GridLayoutGroup get_GridLayoutGroup() { }

	[CompilerGenerated]
	private LocalizeStringEvent get_Header() { }

	[CompilerGenerated]
	private ScrollWithStickyHeadersView get_ScrollWithStickyHeaders() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnRectTransformDimensionsChange() { }

	private void OnScroll(Vector2 deltaPos) { }

	[CompilerGenerated]
	private void set_Container(RectTransform value) { }

	[CompilerGenerated]
	private void set_GridLayoutGroup(GridLayoutGroup value) { }

	[CompilerGenerated]
	private void set_Header(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_ScrollWithStickyHeaders(ScrollWithStickyHeadersView value) { }

	public void SetActive(bool value) { }

	public void SetGridCellSize(Vector2 value) { }

	public void SetHeader(LocalizedString value) { }

	public void UpdateHeaderPosition() { }

}

