namespace Game.Battle.Builder;

public class BuilderDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private InventoryDialogHeaderView <Header>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <ScrollRect>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <ScrollViewport>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private BuilderGroupView[] <GroupViews>k__BackingField; //Field offset: 0x38

	public private BuilderGroupView[] GroupViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InventoryDialogHeaderView Header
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

	[Tooltip("Зона видимости слотов, для эффекта должна быть меньше, чем ViewPort у ScrollRect, если Rect слота не попадает в эту зону, то при его наполнении происходит прокрутка элемента до зоны видимости")]
	public private RectTransform ScrollViewport
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BuilderDialogView() { }

	[CompilerGenerated]
	public BuilderGroupView[] get_GroupViews() { }

	[CompilerGenerated]
	public InventoryDialogHeaderView get_Header() { }

	[CompilerGenerated]
	public ScrollRect get_ScrollRect() { }

	[CompilerGenerated]
	public RectTransform get_ScrollViewport() { }

	[CompilerGenerated]
	private void set_GroupViews(BuilderGroupView[] value) { }

	[CompilerGenerated]
	private void set_Header(InventoryDialogHeaderView value) { }

	[CompilerGenerated]
	private void set_ScrollRect(ScrollRect value) { }

	[CompilerGenerated]
	private void set_ScrollViewport(RectTransform value) { }

}

