namespace Game.Battle.UiUpdater;

public class HudSortViewUpdater : IUpdater
{
	private readonly HudSortedViewsModel _hudSortedViewsModel; //Field offset: 0x10
	private readonly Comparison<SortedView> _comparison; //Field offset: 0x18

	public HudSortViewUpdater(HudSortedViewsModel hudSortedViewsModel) { }

	private static int Compare(SortedView x, SortedView y) { }

	public override void Update() { }

}

