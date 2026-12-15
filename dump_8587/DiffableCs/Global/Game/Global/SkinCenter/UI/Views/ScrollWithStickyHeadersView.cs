namespace Game.Global.SkinCenter.UI.Views;

public class ScrollWithStickyHeadersView : SkinCenterContainerView
{
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <Scroll>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GridWithStickyHeaderView[] <GridWithHeaderViews>k__BackingField; //Field offset: 0x40
	private bool _needRebuild; //Field offset: 0x48

	public GridWithStickyHeaderView[] GridWithHeaderViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private ScrollRect Scroll
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ScrollWithStickyHeadersView() { }

	[CompilerGenerated]
	public GridWithStickyHeaderView[] get_GridWithHeaderViews() { }

	[CompilerGenerated]
	public ScrollRect get_Scroll() { }

	private void LateUpdate() { }

	private void Rebuild() { }

	[CompilerGenerated]
	public void set_GridWithHeaderViews(GridWithStickyHeaderView[] value) { }

	[CompilerGenerated]
	private void set_Scroll(ScrollRect value) { }

	public void SetNeedRebuild() { }

}

