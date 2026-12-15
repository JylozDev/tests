namespace Game.Global.UI.SkinCenter;

public class SkinCenterBreadcrumbViewUpdater : IUpdater
{
	private readonly SkinCenterBreadcrumbModel _breadcrumbModel; //Field offset: 0x10
	private readonly SkinCenterBreadcrumbView _breadcrumbView; //Field offset: 0x18
	private int _updateIterator; //Field offset: 0x20

	public SkinCenterBreadcrumbViewUpdater(SkinCenterBreadcrumbModel breadcrumbModel, SkinCenterBreadcrumbView breadcrumbView) { }

	public override void Update() { }

}

