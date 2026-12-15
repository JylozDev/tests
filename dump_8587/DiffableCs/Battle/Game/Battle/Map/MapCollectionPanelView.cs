namespace Game.Battle.Map;

public class MapCollectionPanelView
{
	internal enum CollectionPanelState : int
	{
		CompletelyHidden = 0,
		Collapsed = 1,
		ShouldBeUnlockedHint = 2,
		Available = 3,
	}

	[EnumInfo(typeof(CollectionPanelState))]
	[SerializeField]
	private EnumStateElement<CollectionPanelState> _collectionPanelState; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private MapCollectionContentView <CollectionView>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ToggleCollectionVisibilityButton>k__BackingField; //Field offset: 0x20

	public private MapCollectionContentView CollectionView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClickButtonView ToggleCollectionVisibilityButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MapCollectionPanelView() { }

	[CompilerGenerated]
	public MapCollectionContentView get_CollectionView() { }

	[CompilerGenerated]
	public ClickButtonView get_ToggleCollectionVisibilityButton() { }

	[CompilerGenerated]
	private void set_CollectionView(MapCollectionContentView value) { }

	[CompilerGenerated]
	private void set_ToggleCollectionVisibilityButton(ClickButtonView value) { }

	public void SetCollectionState(CollectionPanelState state) { }

}

